using UnityEngine;
public class VariableTile : TerrainTile
{

    public bool CanBeStartTile = false;
    public bool isCornerTile = false;
    
    public TileType assignedTile { get; private set; } = TileType.Unassigned;

    
    public override void IsStartTile()
    {
        base.IsStartTile();
        // Debug.Log($"Assigned {gameObject.name} as start tile");
        assignedTile = TileType.Spawn;
    }

    public void AssignTileType(TileType type)
    {
        assignedTile = type;
    }

    public override void ResetTile()
    {
        base.ResetTile();
        assignedTile = TileType.Unassigned;
    }
    
}

