using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
[CreateAssetMenu(fileName = "New Item", menuName = "Inventory/Item")]
public class ItemBase : BaseInfo
{
    public string itemName;
    public Sprite ItemIcon;
    public Slot itemSlot;
    public Rarity itemRarity;
    public int price { get; private set; }


    [Header("Item Base Stats")]
    [SerializeField]
    List<AttributeModification> attributeModifications = new List<AttributeModification>();
    public List<AttributeModification> AttributeModifications => attributeModifications;

    [Header("Item Abilities")]
    public List<Ability> itemAbilities = new List<Ability>();
    public Ability LegendaryAbility = null;

    
    public string GetItemStatText()
    {
        string statText = "";
        foreach (var mod in attributeModifications)
        {
            statText += mod.GetModificationNameSingleLine() + "\n";
        }

        if(itemAbilities.Count > 0) {

            statText += "\n\nAbilities:\n";

            foreach (var ability in itemAbilities)
            {
                statText += ability.abilityVisualName + " (" + ability.abilityDescription +  ")\n";
            }
        }

        
        if(LegendaryAbility != null && LegendaryAbility.abilityType != AbilityType.None)
        {
            statText += "\n\nLegendary Ability:\n";
            statText += LegendaryAbility.abilityVisualName + " (" + LegendaryAbility.abilityDescription + ")\n";
        }

        return statText;
    }

    public void SetPrice(int newPrice)
    {
        price = newPrice;
    }

    /// <summary>
    /// Creates a deep copy of the item so it can be modified at runtime without affecting the asset file.
    /// </summary>
    public ItemBase Clone()
    {
        ItemBase clone = Instantiate(this);
        clone.attributeModifications = new List<AttributeModification>();
        foreach (var mod in this.attributeModifications)
        {
            clone.attributeModifications.Add(mod.Clone());
        }
        // Note: Abilities are currently not cloned deep as they aren't modified at runtime here.
        return clone;
    }
}

public enum AttributeType
{
    Health,
    CurrentHealth,
    AttackDamage,
    CritChance,
    AbilityPoints,
    Armor
}

public enum ModificationType
{
    Flat,
    Percentage
}

public enum Slot
{
    Head,
    Chest,
    Legs,
    Weapon,
    Accessory
}

public enum Rarity
{
    Common,
    Rare,
    Epic,
    Legendary
}

[Serializable]
public class AttributeModification
{
    public AttributeType attributeType;
    public ModificationType modificationType;
    public float value;

    public void Duplicate()
    {
        value *= 2;
    }

    public AttributeModification Clone()
    {
        return new AttributeModification
        {
            attributeType = this.attributeType,
            modificationType = this.modificationType,
            value = this.value
        };
    }

    public string GetModificationName()
    {
        if(attributeType == AttributeType.CritChance) {
            if(modificationType == ModificationType.Percentage) {
                return $"Double your crit chance\n";
            } else {
                return $"{(value >= 0 ? "+" : "")}{value:0.##} Critical Chance\n";
            }
        }

        return $"{(value >= 0 ? "+" : "")}{value:0.##}{(modificationType == ModificationType.Percentage ? "%" : "")} {PlayerStats.GetAttributeName(attributeType)}\n";
    }

    public string GetModificationNameSingleLine()
    {
        if(attributeType == AttributeType.CritChance) {
            if(modificationType == ModificationType.Percentage) {
                return $"Double your crit chance";
            } else {
                return $"{(value >= 0 ? "+" : "")}{value:0.##} Critical Chance";
            }
        }

        return $"{(value >= 0 ? "+" : "")}{value:0.##}{(modificationType == ModificationType.Percentage ? "%" : "")} {PlayerStats.GetAttributeName(attributeType)}";
    }

    
}

