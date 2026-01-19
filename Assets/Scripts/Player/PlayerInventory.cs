using UnityEngine;
using System.Collections.Generic;
public class PlayerInventory : MonoBehaviour
{
    public static PlayerInventory Instance;
    [Header("Equipped Items & Effects")]
    //For each slot, store an item and its associated attribute modifications
    public ItemBase headItem = null;
    public ItemBase chestItem = null;
    public ItemBase legsItem = null;
    public ItemBase weaponItem = null;
    public ItemBase accessoryItem = null;
[Space(10)]
[SerializeField] ItemBase diaperUpgrade;
    [SerializeField] ItemBase excalibur;

    private void Awake() {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void EquipItem(ItemBase newItem, Slot slot = Slot.Head)
    {
        //Remove all modifications from the old item
        EquipItemOnSlot(newItem, slot);

        // Notify PlayerStats that equipment has changed
        if (PlayerStats.Instance != null)
        {
            PlayerStats.Instance.MarkStatsDirty();
        }
    }

    public bool HasDiaperEquipped()
    {
        return legsItem != null && legsItem.itemName == "Diaper";
    }

    public void ConsumeDiaperCharge()
    {
        if(HasDiaperEquipped())
        {
            legsItem = null; //Unequip
            legsItem = diaperUpgrade; //Re-equip with upgraded diaper
        }
    }

    public bool HasBrokenSword()
    {
        return weaponItem != null && weaponItem.itemName == "Broken Sword";
    }

    public void UpgradeToExcalibur()
    {
        if(HasBrokenSword())
        {
            weaponItem = null; //Unequip
            weaponItem = excalibur; //Re-equip with Excalibur
        }
    }

    public bool HasCrimsonAmuletEquipped()
    {
        return accessoryItem != null && accessoryItem.itemName == "Crimson Amulet";
    }

    public void UseCrimsonAmuletCharge()
    {
        if(HasCrimsonAmuletEquipped())
        {
            PlayerStats.Instance.Heal(PlayerStats.Instance.MaxHealth); 
        }
    }

    public ItemBase GetItemOnSlot(Slot slot)
    {
        switch(slot)
        {
            case Slot.Head:
                return headItem;
            case Slot.Chest:
                return chestItem;
            case Slot.Legs:
                return legsItem;
            case Slot.Weapon:
                return weaponItem;
            case Slot.Accessory:
                return accessoryItem;
            default:
                return null;
        }
    }

    public void EquipItemOnSlot(ItemBase item, Slot slot)
    {
        switch(slot)
        {
            case Slot.Head:
                headItem = item;
                break;
            case Slot.Chest:
                chestItem = item;
                break;
            case Slot.Legs:
                legsItem = item;
                break;
            case Slot.Weapon:
                weaponItem = item;
                break;
            case Slot.Accessory:
                accessoryItem = item;
                break;
        }

        // Notify PlayerStats to recalculate next time stats are requested
        if (PlayerStats.Instance != null)
        {
            PlayerStats.Instance.MarkStatsDirty();
        }
    }

    public List<AttributeModification> GetAllItemMods()
    {
        List<AttributeModification> allMods = new List<AttributeModification>();

        ItemBase[] equippedItems = { headItem, chestItem, legsItem, weaponItem, accessoryItem };

        foreach(var equipped in equippedItems)
        {
            if(equipped != null && equipped.AttributeModifications != null)
            {
                allMods.AddRange(equipped.AttributeModifications);
            }
        }

        return allMods;
    }

    public List<Ability> GetEquippedWeaponAbilities()
    {
        if(weaponItem != null && weaponItem.itemAbilities != null)
        {
            return weaponItem.itemAbilities;
        }
        return new List<Ability>();
    }

    public Ability GetEquippedSpecialCombatAbility()
    {
        if(accessoryItem != null && accessoryItem.LegendaryAbility != null)
        {
            return accessoryItem.LegendaryAbility;
        }
        return null;
    }
}

