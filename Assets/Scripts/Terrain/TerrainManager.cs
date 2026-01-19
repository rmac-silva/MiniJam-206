using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TerrainManager : MonoBehaviour
{

    public static TerrainManager Instance;
    [SerializeField] private VariableTile[][] terrainTiles;
    [SerializeField] private List<VariableTile> availableTiles;
    private int numTiles = 4;

    [Header("Generation Tracking")]
    private int spawnedTiles = 0;
    List<VariableTile> candidateTiles;
    private bool isReady = false;
    public bool IsReady => isReady;

    private TileManager tileManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake() {
        tileManager = GetComponent<TileManager>();
        candidateTiles = new List<VariableTile>();

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
    
    void Start()
    {

        //4x4 grid
        terrainTiles = new VariableTile[numTiles][];
        for(int i = 0; i < numTiles; i++)
        {
            terrainTiles[i] = new VariableTile[numTiles];
            for(int j = 0; j < numTiles; j++)
            {
                terrainTiles[i][j] = transform.Find($"{i}{j}").GetComponent<VariableTile>();
                availableTiles.Add(terrainTiles[i][j]);
            }
        }
    }

    private void Update() {
        if(Input.GetKeyDown(KeyCode.G))
        {
            GenerateNewFloor();
        }
    }

    public void GenerateNewFloor()
    {
        StartCoroutine(FloorGeneration());
    }

    private IEnumerator FloorGeneration()
    {
        isReady = false;
        candidateTiles.Clear();
        LoadingScreenManager.Instance.loadingMessage = "Generating Floor Layout";

        GenerateTerrain();
        GuaranteeGeneratedTerrain();
        yield return null;
        LoadingScreenManager.Instance.loadingMessage = "Generating Floor Connections";
        GenerateTerrainConnections();
        yield return null;
        LoadingScreenManager.Instance.loadingMessage = "Generating PoIs";
        tileManager.PlaceTilesOnTerrain();
        yield return null;
        isReady = true;
        LoadingScreenManager.Instance.loadingMessage = "Finishing up";

    }

    public void GenerateTerrain()
    {
        //This function generates the terrain layout.
        spawnedTiles = 0;
        //We always have the spawn tile in the center but disable other tiles
        for(int i = 0; i < numTiles; i++)
        {
            for(int j = 0; j < numTiles; j++)
            {
                
               terrainTiles[i][j].ResetTile();


            }
        }

        //We have to start at the center
        spawnedTiles += 1; //Count the start tile
        GenerateConnections(GetRandomStartTile());

        //Now the randomness starts, perform a check for each cardinal direction, at first 50% chance to spawn a tile either up down right or left
    }

    public void GenerateTerrainConnections()
    {
        //This function iterates each tile and calls the generateConnections function on them
        for(int i = 0; i < numTiles; i++)
        {
            for(int j = 0; j < numTiles; j++)
            {
                terrainTiles[i][j].GenerateConnections();
            }
        }
    }

    public void GuaranteeGeneratedTerrain()
    {
        int minTiles = tileManager.GetMinimumTiles();
        
        if(minTiles >= numTiles * numTiles)
        {
            Debug.LogWarning($"Minimum tiles required ({minTiles}) exceed or equal the total number of tiles ({numTiles * numTiles}). All tiles will be generated.");
            return; //No additional tiles will be generated
        }

        if(spawnedTiles >= minTiles)
        {
            // Debug.Log($"Already generated {spawnedTiles} tiles, which meets the minimum requirement of {minTiles}");
            return; //Already met the minimum requirement
        }

        

        // Debug.Log($"Generated {spawnedTiles} tiles, minimum required is {minTiles}");

        while(spawnedTiles < minTiles)
        {
            // Debug.Log($"Generating {minTiles - spawnedTiles} more tiles to meet minimum requirement");

            //Pick a random tile with at least one valid connection
            int randomIndex = UnityEngine.Random.Range(0, candidateTiles.Count);
            VariableTile tileToExpand = candidateTiles[randomIndex];

            GenerateConnections(tileToExpand, TerrainTile.Directions.None, true);
        }
    }

    void GenerateConnections(VariableTile tile, TerrainTile.Directions mandatoryConnection = TerrainTile.Directions.None, bool postGeneration = false)
    {
        //This function generates the connections for a given tile based on the list of directions provided

        //Flag as generated to prevent infinite loops
        tile.IsGenerated = true;

        //Try and add connections in each direction
        if(!postGeneration)
            tile.Connections = new List<TerrainTile.Directions>();//Reset connections for this tile

        //Add the mandatory connection
        if(mandatoryConnection != TerrainTile.Directions.None)
        {
            // Debug.Log($"Adding mandatory connection {mandatoryConnection} to tile {tile.gameObject.name}");
            tile.Connections.Add(mandatoryConnection);
        }

        List<TerrainTile.Directions> directionsToCheck = new List<TerrainTile.Directions>()
        {
            tile.Connections.Contains(TerrainTile.Directions.Left) ? TerrainTile.Directions.None : TerrainTile.Directions.Left,
            tile.Connections.Contains(TerrainTile.Directions.Right) ? TerrainTile.Directions.None : TerrainTile.Directions.Right,
            tile.Connections.Contains(TerrainTile.Directions.Bottom) ? TerrainTile.Directions.None : TerrainTile.Directions.Bottom,
            tile.Connections.Contains(TerrainTile.Directions.Top) ? TerrainTile.Directions.None : TerrainTile.Directions.Top,
            
        };

        ShuffleDirections(ref directionsToCheck); //Randomize the order of directions to check

        foreach(TerrainTile.Directions direction in directionsToCheck)
        {

            //If the direction is None, skip
            if(direction == TerrainTile.Directions.None)
            {
                continue;
            }

            VariableTile neighborTile = GetTileFromDirection(tile, direction);

            if(neighborTile == null)
            {
                continue; //Cannot establish connection out of bounds
            }

            if(ShouldSpawnTile(tile.GetGenerationProbability()))
            {
                tile.Connections.Add(direction);

                
                if(neighborTile.IsGenerated == true)
                {
                    //Do not call the generation again
                    neighborTile.AddNewConnection(InvertDirection(direction));
                    continue;
                } else
                {
                    //Call terrain generation on this tile
                    neighborTile.ToggleTileActive(true);
                    spawnedTiles += 1;
                    candidateTiles.Add(neighborTile);
                    // Debug.Log($"Generating connections for neighbor tile {neighborTile.gameObject.name} from tile {tile.gameObject.name} towards direction {direction}");
                    GenerateConnections(neighborTile,InvertDirection(direction));
                }
            }
        }

        //In theory only the start tile can have no mandatory connections.
        //Because if another tile doesn't generate a given connection, nobody calls the function GenerateConnections on it
        //And they'll still have more than one connection because someone called it on them
        if(tile.Connections.Count == 0 && mandatoryConnection == TerrainTile.Directions.None) //If the spawner generates nothing, try again
        {
            
            GenerateConnections(tile, mandatoryConnection, postGeneration);
        } 

        return;

    }

    public VariableTile GetRandomStartTile()
    {
        //Iterate the available tiles, and find all the ones marked as start tiles
        List<VariableTile> startTiles = new List<VariableTile>();

        foreach(VariableTile tile in availableTiles)
        {
            if(tile.CanBeStartTile)
            {
                startTiles.Add(tile);
            }
        }

        if(startTiles.Count == 0)
        {
            // Debug.LogError("No start tiles found!");
            return null;
        }

        int randomIndex = UnityEngine.Random.Range(0, startTiles.Count);

        //Record the starting tile
        startTiles[randomIndex].ToggleTileActive(true); //Activate it
        startTiles[randomIndex].IsStartTile(); //Set it as start tile
        candidateTiles.Add(startTiles[randomIndex]); //Add it to the candidate tiles

        return startTiles[randomIndex];
    }

    bool ShouldSpawnTile(float chance)
    {
        return UnityEngine.Random.value < chance;
    }

    public VariableTile GetTileFromDirection(VariableTile currentTile, TerrainTile.Directions direction)
    {

        // Debug.Log($"Getting tile from direction {direction} for tile {currentTile.gameObject.name}");
        Vector2 currentTilePos = GetCoordsFromTile(currentTile);

        if(currentTilePos.x == -1 && currentTilePos.y == -1)
        {
            throw new Exception("Tried to get coordinates from a tile that does not exist in the terrain manager");
        }

        var offset = new Vector2Int(0,0);

        if(direction == TerrainTile.Directions.Left)
        {
            //Return the tile to the left of the current tile
            offset = new Vector2Int(0,-1); //Return the tile to the left column
        }
        else if(direction == TerrainTile.Directions.Right)
        {
            //Return the tile to the right of the current tile
            offset = new Vector2Int(0,1);
        }
        else if(direction == TerrainTile.Directions.Top)
        {
            //Return the tile above the current tile
            offset = new Vector2Int(-1,0); //Go back a row
        }
        else if(direction == TerrainTile.Directions.Bottom)
        {
            //Return the tile below the current tile
            offset = new Vector2Int(1,0);//Advance a row
        }

        Vector2 newTilePos = currentTilePos + new Vector2(offset.x, offset.y);

        return GetTileAtCoords(newTilePos);
    }

    /// <summary>
    /// Returns the index of a given tile in the matrix
    /// </summary>
    /// <param name="tile"></param>
    /// <returns></returns>
    public Vector2 GetCoordsFromTile(VariableTile tile)
    {
        for(int i = 0; i < numTiles; i++)
        {
            for(int j = 0; j < numTiles; j++)
            {
                if(terrainTiles[i][j] == tile)
                {
                    return new Vector2(i, j);
                }
            }
        }

        return new Vector2(-1,-1);
    }

    public VariableTile GetTileAtCoords(Vector2 coords)
    {
        if(coords.x < 0 || coords.x >= numTiles || coords.y < 0 || coords.y >= numTiles)
        {
            return null; //Out of bounds
        }

        return terrainTiles[(int)coords.x][(int)coords.y];
    }

    TerrainTile.Directions InvertDirection(TerrainTile.Directions direction)
    {
        switch(direction)
        {
            case TerrainTile.Directions.Left:
                return TerrainTile.Directions.Right;
            case TerrainTile.Directions.Right:
                return TerrainTile.Directions.Left;
            case TerrainTile.Directions.Top:
                return TerrainTile.Directions.Bottom;
            case TerrainTile.Directions.Bottom:
                return TerrainTile.Directions.Top;
            default:
                throw new System.Exception($"Error getting inverted direction from {direction}");
        }
    }

    private void ShuffleDirections(ref List<TerrainTile.Directions> directions)
    {
        for (int i = 0; i < directions.Count; i++)
        {
            TerrainTile.Directions temp = directions[i];
            int randomIndex = UnityEngine.Random.Range(i, directions.Count);
            directions[i] = directions[randomIndex];
            directions[randomIndex] = temp;
        }
    }

    public List<VariableTile> GetSpawnedTiles()
    {
        return candidateTiles;
    }
}
