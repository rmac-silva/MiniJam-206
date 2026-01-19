using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{

    public static PlayerStats Instance;
    [Header("References")]
    private PlayerInventory playerInventory;

    [Header("Health Variables")]
    public float maxHealth = 100;
    public float missingHealth = 0f;

    [Header("Attack Variables")]
    public float attackDamage = 10;
    public float critChance = 0f;
    public float abilityPoints = 1;
    public float missingAbilityPoints = 0f;
    public List<Ability> weaponAbilities => playerInventory.GetEquippedWeaponAbilities();
    public Ability specialCombatAbility => playerInventory.GetEquippedSpecialCombatAbility();

    [Header("Defense Variables")]
    public float armor = 0;

    [Header("Experience Variables")]
    public float experiencePoints = 0;
    private const int XP_PER_LEVEL = 100;
    public int currentLevel = 1;

    [Header("Adventuring Variables")]
    public int gold = 0;
    public int floorsDescended = 0;
    
    [Header("Level Up Buffs")]
    
    private List<AttributeModification> levelUpBuffs = new List<AttributeModification>();


    [Header("Attributes")]
    public int MaxHealth => Mathf.Clamp(Mathf.RoundToInt(GetAttribute(AttributeType.Health)), 0, int.MaxValue);
    public int CurrentHealth => Mathf.Clamp(Mathf.RoundToInt(GetAttribute(AttributeType.Health)) - Mathf.RoundToInt(missingHealth), 0, int.MaxValue);
    public int AttackDamage => Mathf.Clamp(Mathf.RoundToInt(GetAttribute(AttributeType.AttackDamage)), 0, int.MaxValue);
    public float CritChance => Mathf.Clamp(GetAttribute(AttributeType.CritChance),0,100); // CritChance should be 0-1
    public int MaxAbilityPoints => Mathf.Clamp(Mathf.RoundToInt(GetAttribute(AttributeType.AbilityPoints)), 0, int.MaxValue);
    public int CurrentAbilityPoints => Mathf.Clamp(Mathf.RoundToInt(GetAttribute(AttributeType.AbilityPoints)) - Mathf.RoundToInt(missingAbilityPoints), 0, int.MaxValue);
    public int Armor => Mathf.Clamp(Mathf.RoundToInt(GetAttribute(AttributeType.Armor)), 0, int.MaxValue);


    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        missingHealth = 0f;
        playerInventory = GetComponent<PlayerInventory>();
        MarkStatsDirty();
    }

    
    private bool _areStatsDirty = true;
    private Dictionary<AttributeType, float> _cachedAttributes = new Dictionary<AttributeType, float>();

    public void MarkStatsDirty()
    {
        _areStatsDirty = true;
    }

    public void ResetAbilityPoints()
    {
        missingAbilityPoints = 0;
        MarkStatsDirty();
    }

    private void CalculateStats()
    {
        //Clear cache
        _cachedAttributes.Clear();

        // 1. Collect all modifications from all sources
        List<AttributeModification> allMods = new List<AttributeModification>();
        
        // Add permanent level up buffs
        allMods.AddRange(levelUpBuffs);
        
        // Add item buffs
        allMods.AddRange(playerInventory.GetAllItemMods());

        // 2. Sort them (Flat first, then Percentage)
        // Optimization: Sorting once here is better than sorting inside the loop every frame
        allMods.Sort((a, b) => a.modificationType.CompareTo(b.modificationType));

        // 3. Apply them to every attribute type
        foreach (AttributeType type in Enum.GetValues(typeof(AttributeType)))
        {
            float baseValue = GetBaseValueForAttribute(type);
            float finalValue = baseValue;

            foreach (var mod in allMods)
            {
                if (mod.attributeType == type)
                {
                    if (mod.modificationType == ModificationType.Flat)
                    {
                        finalValue += mod.value;
                    }
                    else if (mod.modificationType == ModificationType.Percentage)
                    {
                        finalValue += finalValue * (mod.value / 100f);
                    }
                }
            }
            
            // Clamp to prevent overflow
            finalValue = Mathf.Clamp(finalValue, 0f, int.MaxValue);
            _cachedAttributes[type] = finalValue;
        }

        _areStatsDirty = false;
    }

    private float GetBaseValueForAttribute(AttributeType attr)
    {
        switch (attr)
        {
            case AttributeType.Health: return maxHealth;
            case AttributeType.AttackDamage: return attackDamage;
            case AttributeType.CritChance: return critChance;
            case AttributeType.AbilityPoints: return abilityPoints;
            case AttributeType.Armor: return armor;
            default: return 0f;
        }
    }
    // ----------------------------

    private void Update() {
        
    }

    public bool BuyItem(int cost) {
        if(gold >= cost) {
            gold -= cost;
            return true;
        } else {
            return false;
        }
    }

    private float GetAttribute(AttributeType attr)
    {
        if (_areStatsDirty)
        {
            CalculateStats();
        }

        if (_cachedAttributes.TryGetValue(attr, out float val))
        {
            return val;
        }

        return GetBaseValueForAttribute(attr); // Fallback if something went wrong
    }

    public void BuffAttribute(AttributeModification mod)
    {
        levelUpBuffs.Add(mod);
        MarkStatsDirty();
    }

    public AttributeModification SmithWeapon() {
        // 1. Get current weapon
        ItemBase weaponAsset = playerInventory.GetItemOnSlot(Slot.Weapon);
        if (weaponAsset == null || weaponAsset.AttributeModifications.Count == 0) return null;

        // 2. Create a unique runtime instance of this weapon
        // This ensures the "buff" stays on this specific object and goes away if swapped
        ItemBase uniqueWeapon = weaponAsset.Clone();

        // 3. Modify the unique version
        List<AttributeModification> weaponMods = uniqueWeapon.AttributeModifications;
        AttributeModification modToDuplicate = weaponMods[UnityEngine.Random.Range(0, weaponMods.Count)];
        modToDuplicate.Duplicate();

        // 4. Put the unique weapon back into the inventory slot
        playerInventory.EquipItemOnSlot(uniqueWeapon, Slot.Weapon);

        return modToDuplicate;
    }
    public AttributeType HalveRandomStat() {
        //Pick a random attribute
        Array attributes = Enum.GetValues(typeof(AttributeType));
        
        AttributeType randomAttribute = (AttributeType)attributes.GetValue(UnityEngine.Random.Range(0, attributes.Length));
        if(randomAttribute == AttributeType.CurrentHealth) {
            randomAttribute = AttributeType.Health;
        }
        //Add a level up buff that duplicates that attribute
        AttributeModification newMod = new AttributeModification
        {
            attributeType = randomAttribute,
            modificationType = ModificationType.Percentage,
            value = -50f
        };
        BuffAttribute(newMod);

        return randomAttribute;
    }
    public AttributeType QuadrupleRandomStat() {
        //Pick a random attribute
        Array attributes = Enum.GetValues(typeof(AttributeType));
        AttributeType randomAttribute = (AttributeType)attributes.GetValue(UnityEngine.Random.Range(0, attributes.Length));
        
        //Add a level up buff that duplicates that attribute
        AttributeModification newMod = new AttributeModification
        {
            attributeType = randomAttribute,
            modificationType = ModificationType.Percentage,
            value = 300f
        };
        BuffAttribute(newMod);

            return randomAttribute;
    }

    // Removed GetAttributeFromType as it is replaced by GetBaseValueForAttribute above

    #region - Combat Functions

    public bool TakeDamage(float damageAmount)
    {
        float damageAfterArmor = damageAmount - Armor;
        if (damageAfterArmor < 0)
        {
            damageAfterArmor = 0;
        }

        missingHealth += damageAfterArmor;
        StatTracker.Instance.RecordDamageTaken(damageAfterArmor);
        if (CurrentHealth <= 0)
        {
            //Handle Player Death
            Debug.Log("Player has died.");
            return true;
        }

        return false;
    }

    public void Heal(float healAmount)
    {
        StatTracker.Instance.RecordHealingReceived(healAmount);
        missingHealth -= healAmount;
        if (missingHealth < 0)
        {
            missingHealth = 0;
        }
    }

    public static string GetAttributeName(AttributeType type)
    {
        switch (type)
        {
            case AttributeType.Health:
                return "Health";
            case AttributeType.CurrentHealth:
                return "Current Health";
            case AttributeType.AttackDamage:
                return "Attack Damage";
            case AttributeType.CritChance:
                return "Crit Chance";
            case AttributeType.AbilityPoints:
                return "Ability Points";
            case AttributeType.Armor:
                return "Armor";
            default:
                return type.ToString();
        }
    }

    public IEnumerator AddExperience(int experiencePoints)
    {
        //Handle adding experience points to the player
        Debug.Log("Player gained " + experiencePoints + " experience points.");
        this.experiencePoints += experiencePoints;

        //Level ratio
        float levelRatio = currentLevel / (float)ScalingManager.Instance.maxPlayerLevel;

        //If enough experience points, level up the player
        while (this.experiencePoints >= XP_PER_LEVEL)
        {
            if(LevelUpOptionGenerator.Instance.IsOpen) {
                //Wait until level up options are closed
                yield return new WaitUntil(() => !LevelUpOptionGenerator.Instance.IsOpen);
            }
            LevelUp();
        }
    }

    public void LevelUp()
    {
        Debug.Log("Player leveled up to level " + currentLevel);
        //Level ratio
        float levelRatio = currentLevel / (float)ScalingManager.Instance.maxPlayerLevel;

        this.experiencePoints -= XP_PER_LEVEL; //Subtract XP
        currentLevel += 1;
        LevelUpOptionGenerator.Instance.ShowLevelUpOptions();
    }

    public void AddGold(int amount)
    {
        gold += amount;
        Debug.Log("Player gained " + amount + " gold. Total gold: " + gold);
    }

    public bool PurchaseItem(int cost)
    {
        if (gold >= cost)
        {
            gold -= cost;
            Debug.Log("Player purchased an item for " + cost + " gold. Remaining gold: " + gold);
            return true;
        }
        else
        {
            Debug.Log("Not enough gold to purchase item.");
            return false;
        }
    }
    
    public void DescendFloor()
    {
        floorsDescended += 1;

        //Notify UI
        Debug.Log("Player descended to floor " + floorsDescended);
    }

    /// <summary>
    /// Use ability points
    /// </summary>
    /// <param name="amount"></param>
    public void UseAbilityPoints(int amount)
    {
        missingAbilityPoints += amount;
        if (missingAbilityPoints < 0)
        {
            missingAbilityPoints = 0;
        }
    }


    #endregion
}

