///-----------------------------------------------------------------------
/// BaseInfo.cs
/// Holds information about a specific encounter type, including its encounter probabilities.
/// This class is meant to be extended for specific encounter types (shop, enemies, events, etc...)
/// -----------------------------------------------------------------------
using System;
using UnityEngine;

public class BaseInfo : ScriptableObject
{
    
}

[Serializable]
public class EncounterProbability
{
    //Add a modifier called MinFloor, to specify the minimum floor this encounter can appear on
    public BaseInfo EncounterInfo;
    public float Probability;
}