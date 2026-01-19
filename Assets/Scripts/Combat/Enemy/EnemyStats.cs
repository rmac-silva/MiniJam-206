///---------------------------------------------------------------------
/// EnemyStats.cs
/// This class will hold the information about the enemy, such as health, missing health and attack power.
/// It will also be this script responsible for scaling the enemies according to the floor level
/// ---------------------------------------------------------------------

using UnityEngine;
using UnityEngine.UI;

public class EnemyStats : MonoBehaviour
{
    public static EnemyStats Instance;


    [Header("UI References")]

    [Header("Stats")]
    private EnemyInfo enemyStats;
    private int missingHealth;
    private int stunnedTurns = 0;


    public int MaxHealth => GetScaledHealth();
    public int CurrentHealth => MaxHealth - missingHealth;
    public int AttackPower => GetScaledDamage();

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private int GetScaledHealth()
    {
        int floorLevel = FloorManager.Instance.CurrentFloorLevel;
        
        float healthValue = ScalingManager.Instance.GetHealthScalingForFloorForEnemy(floorLevel, enemyStats);
        Debug.Log("[EnemyStats] Scaling health, got: " + healthValue);
        return Mathf.RoundToInt(healthValue);
    }

    private int GetScaledDamage()
    {
        
        int floorLevel = FloorManager.Instance.CurrentFloorLevel;
        
        float attackDamage = ScalingManager.Instance.GetDamageScalingForFloorForEnemy(floorLevel, enemyStats);

        Debug.Log("[EnemyStats] Scaling damage with multiplier: " + attackDamage);
        return Mathf.RoundToInt(attackDamage);
    }

    public void LoadStats(EnemyInfo enemyInfo)
    {
        missingHealth = 0;
        enemyStats = enemyInfo;
    }

    public bool DamageEnemy(int damageAmount)
    {
        missingHealth += damageAmount;
        if(missingHealth > MaxHealth)
        {
            missingHealth = MaxHealth;
        }
        return CurrentHealth <= 0;
    }

    public void StunEnemy(int turns)
    {
        stunnedTurns += turns;
    }

    public bool IsStunned()
    {
        if(stunnedTurns > 0)
        {
            stunnedTurns--;
            return true;
        }
        return false;
    }
    
}