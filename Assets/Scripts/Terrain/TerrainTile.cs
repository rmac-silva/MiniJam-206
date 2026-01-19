using System;
using System.Collections.Generic;

using UnityEngine;

[Serializable]
public enum TileType
    {
        Spawn,
        Exit,
        Enemy,
        PoI,
        Empty,
        Unassigned
    }
public abstract class TerrainTile : MonoBehaviour
{
    

    public enum Directions
    {
        Left,
        Right,
        Top,
        Bottom,
        None
    }

    [Header("Parents")]
    [SerializeField] private Transform wallParent;
    [SerializeField] private Transform corridorParent;

    [Header("Tile Corridors")]
    [SerializeField] protected GameObject LeftCorridor;
    [SerializeField] protected GameObject RightCorridor;
    [SerializeField] protected GameObject TopCorridor;
    [SerializeField] protected GameObject BottomCorridor;

    [Header("Walls")]
    [SerializeField] protected GameObject LeftWall;
    [SerializeField] protected GameObject LeftWallWithGap;
    [SerializeField] protected GameObject RightWall;
    [SerializeField] protected GameObject RightWallWithGap;
    [SerializeField] protected GameObject TopWall;
    [SerializeField] protected GameObject TopWallWithGap;
    [SerializeField] protected GameObject BottomWall;
    [SerializeField] protected GameObject BottomWallWithGap;

    [Header("Parameters")]
    public List<Directions> Connections;
    public List<ProbabilityModifier> ProbabilityModifiers;
    public bool IsGenerated = false;



    protected void Awake()
    {

        if (wallParent == null)
        {
            wallParent = transform.Find("Objects").Find("Walls");
        }

        if (corridorParent == null)
        {
            corridorParent = transform.Find("Objects").Find("Corridors");
        }

        if (LeftCorridor == null)
        {
            LeftCorridor = corridorParent.Find("LeftCorridor").gameObject;
            //Debug.Log($"[Tile {this.gameObject.name}] Assigned Left Corridors");

        }
        if (RightCorridor == null)
        {
            RightCorridor = corridorParent.Find("RightCorridor").gameObject;
            //Debug.Log($"[Tile {this.gameObject.name}] Assigned Right Corridors");

        }
        if (TopCorridor == null)
        {
            TopCorridor = corridorParent.Find("TopCorridor").gameObject;
            //Debug.Log($"[Tile {this.gameObject.name}] Assigned Top Corridors");

        }
        if (BottomCorridor == null)
        {
            BottomCorridor = corridorParent.Find("BottomCorridor").gameObject;
            //Debug.Log($"[Tile {this.gameObject.name}] Assigned Bottom Corridors");

        }

        if (LeftWall == null)
        {
            LeftWall = wallParent.Find("LeftWallNoGap").gameObject;
            LeftWallWithGap = wallParent.Find("LeftWallWithGap").gameObject;
            //Debug.Log($"[Tile {this.gameObject.name}] Assigned Left Walls");
        }
        if (RightWall == null)
        {
            RightWall = wallParent.Find("RightWallNoGap").gameObject;
            RightWallWithGap = wallParent.Find("RightWallWithGap").gameObject;
            //Debug.Log($"[Tile {this.gameObject.name}] Assigned Right Walls");

        }
        if (BottomWall == null)
        {
            BottomWall = wallParent.Find("BottomWallNoGap").gameObject;
            BottomWallWithGap = wallParent.Find("BottomWallWithGap").gameObject;
            //Debug.Log($"[Tile {this.gameObject.name}] Assigned Bottom Walls");
        }
        if (TopWall == null)
        {
            TopWall = wallParent.Find("TopWallNoGap").gameObject;
            TopWallWithGap = wallParent.Find("TopWallWithGap").gameObject;
            //Debug.Log($"[Tile {this.gameObject.name}] Assigned Top Walls");
        }
    }

    public void AddNewConnection(Directions newDirection)
    {
        if(!Connections.Contains(newDirection))
        {
            Connections.Add(newDirection);
        }
    }

    public void SetCorridors(bool left, bool right, bool top, bool bottom)
    {
        
        LeftCorridor.SetActive(left);
        LeftWall.SetActive(!left);
        LeftWallWithGap.SetActive(left);
    

    
        RightCorridor.SetActive(right);
        RightWall.SetActive(!right);
        RightWallWithGap.SetActive(right);
    

    
        TopCorridor.SetActive(top);
        TopWall.SetActive(!top);
        TopWallWithGap.SetActive(top);
    
    
        BottomCorridor.SetActive(bottom);
        BottomWall.SetActive(!bottom);
        BottomWallWithGap.SetActive(bottom);
        
    }

    public virtual float GetGenerationProbability()
    {
        if (ProbabilityModifiers == null || ProbabilityModifiers.Count == 0)
        {
            Debug.LogWarning($"[Tile {this.gameObject.name}] No probability modifiers defined for {Connections.Count}.");
            return 0f; //No modifiers, return full probability
        }

        if (Connections.Count >= ProbabilityModifiers.Count)
        {
            //Debug.LogWarning($"[Tile {this.gameObject.name}] Connections exceed defined probability modifiers.");
            return 0f; //Max connections reached, no chance to generate more
        }

        return ProbabilityModifiers[Connections.Count].ProbabilityOfNewConnection;
    }

    public virtual void IsStartTile()
    {
        //Tell this tile they're the start tile

        //At high level we need to redefine the probabilities
        ProbabilityModifiers = new List<ProbabilityModifier>()
        {
            new ProbabilityModifier(){NumExistingConnections = 0, ProbabilityOfNewConnection = 1f},
            new ProbabilityModifier(){NumExistingConnections = 1, ProbabilityOfNewConnection = .75f},
            new ProbabilityModifier(){NumExistingConnections = 2, ProbabilityOfNewConnection = 0.5f},
            new ProbabilityModifier(){NumExistingConnections = 3, ProbabilityOfNewConnection = 0.25f},
        };
    }

    public virtual void ResetTile()
    {
        Connections.Clear();
        IsGenerated = false;

        //Reset corridors and walls
        SetCorridors(false, false, false, false);
        ToggleTileActive(false);

        //Wipe children
        foreach(Transform child in transform)
        {
            if(child.name == "Objects" ) continue;
            
            Destroy(child.gameObject);
        }

        
    }

    public void ToggleTileActive(bool isActive)
    {
        gameObject.SetActive(isActive);
    }


    public virtual void GenerateConnections()
    {
        SetCorridors(
            Connections.Contains(Directions.Left),
            Connections.Contains(Directions.Right),
            Connections.Contains(Directions.Top),
            Connections.Contains(Directions.Bottom)
        );
    }




}

[Serializable]
public class ProbabilityModifier
{
    [Tooltip("The number of existing connections on the tile.")]
    [Range(0, 4)]
    public int NumExistingConnections;
    [Tooltip("The modifier value to be applied based on existing connections.")]
    [Range(0, 1)]
    public float ProbabilityOfNewConnection;
}