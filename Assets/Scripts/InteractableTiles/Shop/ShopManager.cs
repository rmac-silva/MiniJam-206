using System;
using System.Collections.Generic;

using UnityEngine;

public class ShopScript : MonoBehaviour
{

    [SerializeField]private List<ShopItem> commonItemsForSale = new List<ShopItem>();
    [SerializeField]private List<ShopItem> rareItemsForSale = new List<ShopItem>();
    [SerializeField]private List<ShopItem> epicItemsForSale = new List<ShopItem>();
    [SerializeField]private List<ShopItem> legendaryItemsForSale = new List<ShopItem>();
    [SerializeField]private List<ShopItemAsset> shopSlots = new List<ShopItemAsset>();

    [Space(10)]
    [Header("Generation Settings")]
    [Range(0, 1)]
    public float commonDropChance = 0.5f;
    [Range(0, 1)]
    public float rareDropChance = 0.3f;
    [Range(0, 1)]
    public float epicDropChance = 0.15f;
    [Range(0, 1)]
    public float legendaryDropChance = 0.05f;

    
    private void Start() {
        //Fetch 3 items to sell
        GenerateShopItems();
    }

    private void GenerateShopItems() {
        //Use weights to randomly select items to sell

        for(int i = 0; i < shopSlots.Count; i++) {
            //Decide rarity first
            Rarity selectedRarity = RollForItemRarity();

            ItemBase itemToSell = null;

            switch(selectedRarity) {
                case Rarity.Common:
                    itemToSell = RollForItemFromList(commonItemsForSale);
                    break;
                case Rarity.Rare:
                    itemToSell = RollForItemFromList(rareItemsForSale);
                    break;
                case Rarity.Epic:
                    itemToSell = RollForItemFromList(epicItemsForSale);
                    break;
                case Rarity.Legendary:
                    itemToSell = RollForItemFromList(legendaryItemsForSale);
                    break;
            }

            if(itemToSell != null) {
                shopSlots[i].setItemInfo(itemToSell);
            }
        }
    }

    private ItemBase RollForItemFromList(List<ShopItem> itemsList) {
        
        // Guard against empty list
        if (itemsList == null || itemsList.Count == 0) {
            return null;
        }

        List<ItemBase> items = new List<ItemBase>();
        List<float> weights = new List<float>();

        foreach(ShopItem shopItem in itemsList) {
            if (shopItem != null && shopItem.itemInfo != null) {
                items.Add(shopItem.itemInfo);
                weights.Add(shopItem.weight);
            }
        }

        // Guard against no valid items
        if (items.Count == 0) {
            return null;
        }

        ItemBase selectedItem = ProbabilityUtils.GetWeightedRandom(items.ToArray(), weights.ToArray());
        
        // Guard against null return from GetWeightedRandom
        if (selectedItem != null) {
            selectedItem.SetPrice(GetPriceFromRarity(selectedItem.itemRarity));
        }
        
        return selectedItem;
    }

    private Rarity RollForItemRarity()
    {
        float roll = UnityEngine.Random.Range(0f, 1f);

        if(roll <= commonDropChance) {
            return Rarity.Common;
        } else if(roll <= commonDropChance + rareDropChance) {
            return Rarity.Rare;
        } else if(roll <= commonDropChance + rareDropChance + epicDropChance) {
            return Rarity.Epic;
        } else {
            return Rarity.Legendary;
        }
    }



    private int GetPriceFromRarity(Rarity rarity)
    {
        switch (rarity)
        {
            case Rarity.Common:
                return 10; // 5-10
            case Rarity.Rare:
                return 30; // 15-25
            case Rarity.Epic:
                return 70; // 30-50
            case Rarity.Legendary:
                return 150; // 80-120
            default:
                return 0;
        }
    }
}

[Serializable]
public class ShopItem
{
    public ItemBase itemInfo;
    [Range(0f, 1f)]
    public float weight;
}
