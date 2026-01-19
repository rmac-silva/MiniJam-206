/// -------------------------
/// TileManager.cs 
/// This tile will be called to populate the existing TerrainTiles as actual tiles in the game.
/// So far we have four types of tiles:
/// - SpawnTile, which is the starting tile. It's where the player starts the level.
/// - ExitTile, which is the tile that contains the exit to the next level.
/// - MiscTile (Shop, Loot)
/// - EnemyTile, which contains an enemy to fight.
/// -------------------------

using System;
using System.Collections.Generic;
using UnityEngine;



public class TileManager : MonoBehaviour
{
    

    [SerializeField] private TileSetting[] TileSettings;

    [Header("References")]
    [SerializeField] GameObject SpawnTilePrefab;
    [SerializeField] GameObject ExitTilePrefab;
    [SerializeField] GameObject EnemyTilePrefab;
    [SerializeField] GameObject EmptyTilePrefab;
    [SerializeField] GameObject PoiTilePrefab;


    [Header("Vars")]
    
    public TerrainTile spawnTile;
    [SerializeField] private GameObject player;
    private TerrainManager terrainManager;
    private Dictionary<TileType, int> tileTypeCount = new Dictionary<TileType, int>();


    private void Awake() {
        terrainManager = GetComponent<TerrainManager>();
    }

    public int GetMinimumTiles()
    {
        int total = 1; //Start tile

        foreach(TileSetting setting in TileSettings)
        {
            total += setting.Minimum;
        }

        return Mathf.RoundToInt(total*1.5f); //Add 50% buffer;
    }

    public void PlaceTilesOnTerrain()
    {
        //Fetch spawned tiles (unassigned except for the start tile)
        List<VariableTile> spawnedTiles = terrainManager.GetSpawnedTiles();

        //Reset counting dictionary
        tileTypeCount.Clear();

        //Initialize counting dictionary
        foreach(TileSetting setting in TileSettings)
        {
            tileTypeCount[setting.Type] = 0;
        }

        tileTypeCount[TileType.Spawn] = 1; //Account for start tile

        ShuffleTerrainTiles(ref spawnedTiles);


        foreach(VariableTile tile in spawnedTiles)
        {
            if(tile.assignedTile == TileType.Spawn)
            {
                // Debug.Log($"Found existing spawn tile {tile.gameObject.name}");
                spawnTile = tile;
                Instantiate(SpawnTilePrefab, tile.transform.position + new Vector3(0,0,-.1f), Quaternion.identity, tile.transform);
            } else if(tile.assignedTile == TileType.Unassigned) //Sanity check, only attribute whose types are unassigned.
            {
                //Not a spawn tile, assign based on settings
                TileType newType = GetTileType();
                tile.AssignTileType(newType);
                Debug.Log($"Assigning tile {tile.gameObject.name} as type {newType}");
                InstatiateTile(tile, newType);
            }
        }

        //Move player to Spawn Tile
        MovePlayer();
        
    }

    private void MovePlayer()
    {
        
        if(player != null)
        {
            player.transform.position = spawnTile.transform.position; //Offset to be above ground
        } else
        {
            Debug.LogError("Could not find player or spawn tile to move player to!");
        }
    }

    private void InstatiateTile(VariableTile tile, TileType newType)
    {
        switch (newType)
        {
            case TileType.Exit:
                Instantiate(ExitTilePrefab, tile.transform.position + new Vector3(0,0,-.1f), Quaternion.identity, tile.transform);
                break;
            case TileType.PoI:
                Instantiate(PoiTilePrefab, tile.transform.position + new Vector3(0,0,-.1f), Quaternion.identity, tile.transform);
                break;
            
            case TileType.Enemy:
                Instantiate(EnemyTilePrefab, tile.transform.position + new Vector3(0,0,-.1f), Quaternion.identity, tile.transform);
                break;
            case TileType.Empty:
                Instantiate(EmptyTilePrefab, tile.transform.position + new Vector3(0,0,-.1f), Quaternion.identity, tile.transform);
                break;
            default:
                Debug.LogError($"Unhandled tile type {newType} assigned to tile {tile.gameObject.name}");
                break;
        }
    }

    private void ShuffleTerrainTiles(ref List<VariableTile> tiles)
    {
        int n = tiles.Count;
        for (int i = 0; i < n; i++)
        {
            int randomIndex = UnityEngine.Random.Range(i, n);
            VariableTile temp = tiles[i];
            tiles[i] = tiles[randomIndex];
            tiles[randomIndex] = temp;
        }
    }

    private TileType GetTileType()
    {
        //Returns a tile type randomly

        //List of possible tile types for this generation iteration
        List<TileTypeProbability> possibleTypes = new List<TileTypeProbability>();

        //First check for types whose minimums have not been met
        foreach(TileSetting setting in TileSettings)
        {
            
            if(tileTypeCount[setting.Type] < setting.Minimum)
            {
                possibleTypes.Add(new TileTypeProbability { Type = setting.Type, Probability = setting.SpawnProbability });
            }
        }

        //If there's no minimums
        if(possibleTypes.Count == 0)
        {
            //Load all types that have not exceeded maximums
            foreach(TileSetting setting in TileSettings)
            {
                if(tileTypeCount[setting.Type] < setting.Maximum)
                {
                    possibleTypes.Add(new TileTypeProbability { Type = setting.Type, Probability = setting.SpawnProbability });
                }
            }

            //Now select based on probability weights. PossibleTypes holds all the tile types that can still be spawned.
            TileType selectedType = GetWeightedRandom(possibleTypes.ToArray());
            tileTypeCount[selectedType] += 1;
            return selectedType;

        } else
        {
            Debug.Log($"Minimums not met, selecting from {possibleTypes.Count} possible types.");

            //Debug print of every possible type
            foreach(var typeProb in possibleTypes)
            {
                Debug.Log($"Type: {typeProb.Type} hasn't met a minimum of {tileTypeCount[typeProb.Type]} / {Array.Find(TileSettings, t => t.Type == typeProb.Type).Minimum}");
            }

            //There's still minimums to meet, return a random from possible types
            int randomIndex = UnityEngine.Random.Range(0, possibleTypes.Count); //Each has equal probability
            TileType selectedType = possibleTypes[randomIndex].Type;
            tileTypeCount[selectedType] += 1;
            Debug.Log($"[Minimums] Selected tile type {selectedType}.");
            return selectedType;
        }
        
    }

    private TileType GetWeightedRandom(TileTypeProbability[] elements)
    {
        
        // 1. Calculate the sum of all probabilities
        float total = 0;
        foreach (TileTypeProbability element in elements) total += element.Probability;

        // 2. Pick a random number between 0 and the total
        float randomPoint = UnityEngine.Random.value * total;

        // 3. Loop through probabilities and subtract them from the random point
        for (int i = 0; i < elements.Length; i++)
        {
            if (randomPoint < elements[i].Probability)
            {
                return elements[i].Type;
            }
            randomPoint -= elements[i].Probability;
        }

        return elements[elements.Length - 1].Type; // Fallback
    }
    
}

[Serializable]
public class TileSetting
{
    public TileType Type;
    [Range(0,5)]
    public int Minimum;
    [Range(0,15)]
    public int Maximum;

    [Range(0f,1f)][Tooltip("The probability of this tile spawning when the minimums have been met.")]
    public float SpawnProbability;
}

public class TileTypeProbability
{
    public TileType Type;
    public float Probability;
}