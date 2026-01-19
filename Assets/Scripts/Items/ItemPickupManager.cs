using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class ItemPickupManager : MonoBehaviour
{

    public static ItemPickupManager Instance;
    public UnityEvent<bool> OnChoiceMade;

    [Header("Colors")]
    [SerializeField] private Color commonColor = Color.white;
    [SerializeField] private Color rareColor = Color.blue;
    [SerializeField] private Color epicColor = Color.magenta;
    [SerializeField] private Color legendaryColor = Color.softYellow;

    [Header("UI References")]
    [SerializeField] private GameObject BackgroundImage;

    [Header("Old Item Refs")]
    [SerializeField] private TextMeshProUGUI itemSlotoldText;
    [SerializeField] private TextMeshProUGUI itemNameoldText;
    [SerializeField] private TextMeshProUGUI itemStatsoldText;
    private ItemBase oldItem;

    [Header("New Item Refs")]
    [SerializeField] private TextMeshProUGUI itemSlotnewText;
    [SerializeField] private TextMeshProUGUI itemNamenewText;
    [SerializeField] private TextMeshProUGUI itemStatnewText;
    private ItemBase newItem;

    public bool IsOpen => BackgroundImage.activeSelf;

    private void Awake() {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void HideItemComparison()
    {
        BackgroundImage.SetActive(false);
    }

    public void EquipItemFromComparison()
    {
        
        
        OnChoiceMade.Invoke(true);
    }

    public void GiveItemToPlayer()
    {
        PlayerInventory.Instance.EquipItemOnSlot(newItem, newItem.itemSlot);
        SoundManager.Instance.PlayEquipSound();
        StatTracker.Instance.RecordItemCollected();
        //Hide the UI
        HideItemComparison();
    }

    public void DiscardItemFromComparison()
    {
        //Just hide the UI
        HideItemComparison();
        OnChoiceMade.Invoke(false);
    }

    private Color GetColorForRarity(Rarity rarity)
    {
        switch (rarity)
        {
            case Rarity.Common:
                return commonColor;
            case Rarity.Rare:
                return rareColor;
            case Rarity.Epic:
                return epicColor;
            case Rarity.Legendary:
                return legendaryColor;
            default:
                return commonColor;
        }
    }

    public void ShowItemComparison(ItemBase itemInfo)
    {
        BackgroundImage.SetActive(true);

        //Load item info
        oldItem = PlayerInventory.Instance.GetItemOnSlot(itemInfo.itemSlot);
        newItem = itemInfo;

        if (oldItem != null)
        {
            itemSlotoldText.text = oldItem.itemSlot.ToString();
            itemNameoldText.text = oldItem.itemName;
            itemNameoldText.color = GetColorForRarity(oldItem.itemRarity);
            itemStatsoldText.text = oldItem.GetItemStatText();
        }
        else
        {
            itemSlotoldText.text = "Empty Slot";
            itemNameoldText.text = "No Item";
            itemStatsoldText.text = "-";
        }

        //New Item Info
        itemSlotnewText.text = itemInfo.itemSlot.ToString();
        itemNamenewText.text = itemInfo.itemName;
        itemNamenewText.color = GetColorForRarity(itemInfo.itemRarity);
        itemStatnewText.text = itemInfo.GetItemStatText();
    }
}
