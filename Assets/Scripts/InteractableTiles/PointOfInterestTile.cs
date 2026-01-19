using System;
using System.Collections.Generic;
using UnityEngine;

public class PointOfInterestTile : MonoBehaviour
{
    [SerializeField] private List<POITileData> possiblePOITiles = new List<POITileData>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GeneratePOI();
    }

    private void GeneratePOI()
    {
        if (possiblePOITiles.Count == 0) return;

        List<GameObject> pois = new List<GameObject>();
        List<float> weights = new List<float>();

        foreach (var poiData in possiblePOITiles)
        {
            pois.Add(poiData.poiType);
            weights.Add(poiData.weight);
        }

        GameObject selectedPOI = ProbabilityUtils.GetWeightedRandom(pois.ToArray(),weights.ToArray());
        Instantiate(selectedPOI, transform.position, Quaternion.identity, this.transform.parent);
        
        Destroy(this.gameObject);
    }
}

[Serializable]
public class POITileData
{
    public GameObject poiType;
    [Range(0f,1f)]
    public float weight;
}