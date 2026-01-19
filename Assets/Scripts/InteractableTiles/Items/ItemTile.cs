using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ItemTile : InteractableTile
{
    [Header("Item Tile Data")]
    //A list of possible items that can appear, separated by rarity
    public List<ItemTileData> commonItems = new List<ItemTileData>();
    public List<ItemTileData> rareItems = new List<ItemTileData>();
    public List<ItemTileData> epicItems = new List<ItemTileData>();
    public List<ItemTileData> legendaryItems = new List<ItemTileData>();

    [Header("Generation Settings")]
    [Range(0, 1)]
    public float commonDropChance = 0.5f;
    [Range(0, 1)]
    public float rareDropChance = 0.3f;
    [Range(0, 1)]
    public float epicDropChance = 0.15f;
    [Range(0, 1)]
    public float legendaryDropChance = 0.05f;

    ItemBase itemInfo;
    
    


    public override void OnPlayerInteract()
    {
        base.OnPlayerInteract();
        OpenChest();
    }

    public void OpenChest()
    {
        //First roll for category (rarity)
        float roll = UnityEngine.Random.value;
        List<ItemTileData> selectedCategory = commonItems;
        if (roll <= legendaryDropChance && legendaryItems.Count > 0)
        {
            itemInfo = SelectRandomItemFromCategory(legendaryItems);
        }
        else if (roll <= epicDropChance + legendaryDropChance && epicItems.Count > 0)
        {
            itemInfo = SelectRandomItemFromCategory(epicItems);
        }
        else if (roll <= rareDropChance + epicDropChance + legendaryDropChance && rareItems.Count > 0)
        {
            itemInfo = SelectRandomItemFromCategory(rareItems);
        }
        else
        {
            itemInfo = SelectRandomItemFromCategory(commonItems);
        }

        //Play sfx
        SoundManager.Instance.PlayOpenChest();

        Debug.Log("Obtained item: " + itemInfo.itemName);
        
        ItemPickupManager.Instance.OnChoiceMade.AddListener(DeleteChest);

        //Spawn the UI popup to show the item obtained
        ItemPickupManager.Instance.ShowItemComparison(itemInfo);
    }

    private void DeleteChest(bool success)
    {
        //Destroy the chest object after opening
        if(success)
        {
            ItemPickupManager.Instance.GiveItemToPlayer();
            ItemPickupManager.Instance.OnChoiceMade.RemoveListener(DeleteChest);
        }
        Destroy(gameObject);
    }

    private ItemBase SelectRandomItemFromCategory(List<ItemTileData> category)
    {
        List<ItemBase> items = new List<ItemBase>();
        List<float> weights = new List<float>();

        foreach (ItemTileData itemData in category)
        {
            items.Add(itemData.Item);
            weights.Add(itemData.Weight);
        }

        itemInfo = ProbabilityUtils.GetWeightedRandom(items.ToArray(), weights.ToArray());
        return itemInfo;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            ShowPopUp("Press 'E' to open chest");
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            HidePopUp();
        }
    }
}



[Serializable]
public class ItemTileData
{
    public ItemBase Item;
    
    public float Weight;
}
