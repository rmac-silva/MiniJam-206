using System;
using System.Collections.Generic;
using UnityEngine;

public class ScalingManager : MonoBehaviour
{
    public static ScalingManager Instance;

    [Header("Game Settings")]
    public int maxFloorLevel = 100;
    public int maxPlayerLevel = 300;

    

    
    [Space]
    [Header("Enemy Health Scaling")]
    public AnimationCurve enemyHealthScalingCurve;
    [Range(0f,100f)]
    public float enemyHealthScalingBase = 1f;
    [Header("Enemy Damage Scaling")]
    [Range(0f,100f)]
    public float enemyDamageScalingBase = 1f;
    public AnimationCurve enemyDamageScalingCurve;

    
    [Space]
    [SerializeField] private List<ScalingSettings> enemyScalingSettings = new List<ScalingSettings>();

    private void Awake() {
        if(Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public float GetHealthScalingForFloorForEnemy(int floorLevel, EnemyInfo enemy)
    {   
        Debug.Log("Function X value is " + ((((float)floorLevel-1) / maxFloorLevel)));
        float baseMod = enemyHealthScalingCurve.Evaluate((((float)floorLevel-1) / maxFloorLevel)) * enemyHealthScalingBase;
        Debug.Log("[ScalingManager] Health scaling base mod for floor " + floorLevel + " is " + baseMod + "from values: " + enemyHealthScalingCurve.Evaluate((((float)floorLevel-1) / maxFloorLevel)) + " * " + enemyHealthScalingBase);
        float healthModOfEnemy = GetHealthModForEnemy(enemy);
        return baseMod * healthModOfEnemy;
    }

    public float GetDamageScalingForFloorForEnemy(int floorLevel, EnemyInfo enemy)
    {
        float baseMod = enemyDamageScalingCurve.Evaluate((((float)floorLevel-1) / maxFloorLevel)) * enemyDamageScalingBase;
        float damageModOfEnemy = GetDamageModForEnemy(enemy);
        return baseMod * damageModOfEnemy;
    }

    public float GetHealthModForEnemy(EnemyInfo enemy)
    {
        foreach(var setting in enemyScalingSettings)
        {
            if(setting.enemy == enemy)
            {
                return setting.healthMod;
            }
        }

        return 1f; //Default no scaling
    }

    public float GetDamageModForEnemy(EnemyInfo enemy)
    {
        foreach (var setting in enemyScalingSettings)
        {
            if (setting.enemy == enemy)
            {
                return setting.damageMod;
            }
        }

        return 1f; //Default no scaling
    }
}

[Serializable]
public class ScalingSettings
{
    public EnemyInfo enemy;
    [Range(0f,3f)]
    public float healthMod;
    [Range(0f,3f)]
    public float damageMod;
}
