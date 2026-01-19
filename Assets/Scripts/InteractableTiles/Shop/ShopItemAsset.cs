using UnityEngine;
using System;
using UnityEngine.UI;
using System.Collections;
using TMPro;



public class ShopItemAsset : InteractableTile
{
    public ItemBase itemInfo;
    
    [SerializeField] private TextMeshProUGUI priceText;

    [Header("Animation Parameters")]
    [SerializeField][Range(0f, 1f)] private float floatAmplitude = 0.1f;
    [SerializeField][Range(0f, 10f)] private float floatSpeed = 1f;
    [SerializeField] private SpriteRenderer itemIconRenderer;
    private bool animating = false;
    
    private void Start() {
        
    }

    private IEnumerator AnimateItemIcon()
    {
        animating = true;
        while (true)
        {
            //Move item up and down
            if(itemInfo == null)
            {
                break;
            } else
            {
                //Float up and down 
                float newY = Mathf.Sin(Time.time * floatSpeed) * floatAmplitude;
                itemIconRenderer.transform.localPosition = new Vector3(itemIconRenderer.transform.localPosition.x, newY, itemIconRenderer.transform.localPosition.z);

                yield return null;
            }

        } 

        animating = false;
    }

    public override void OnPlayerInteract()
    {
        base.OnPlayerInteract();
        Debug.Log($"[ShopItem] Interacted with shop item: {itemInfo.itemName} for price {itemInfo.price}");
        
        // Show item comparison UI
        ItemPickupManager.Instance.ShowItemComparison(itemInfo);
        ItemPickupManager.Instance.OnChoiceMade.AddListener(ProcessPurchase);
    }

    private void ProcessPurchase(bool pickedUp)
    {
        if(pickedUp)
        {
            //Try to buy it
            bool success = PlayerStats.Instance.BuyItem(itemInfo.price);

            //If successful, equip the item
            if(success) {
                SoundManager.Instance.PlayPurchasedSound();

                ItemPickupManager.Instance.GiveItemToPlayer();
                ItemPickupManager.Instance.OnChoiceMade.RemoveListener(ProcessPurchase);
            
                
                PopupManager.Instance.CreatePopup($"Purchased {itemInfo.itemName} for {itemInfo.price} gold!",this.transform.position, Color.green);
                Destroy(this.gameObject); //Remove the item from the shop
            } else {
                ItemPickupManager.Instance.HideItemComparison();
                SoundManager.Instance.PlayFailedAction();
                PopupManager.Instance.CreatePopup($"Not enough gold to purchase {itemInfo.itemName}.", this.transform.position, Color.red);
                hasBeenInteractedWith = false;
            }
        } else
        {
            hasBeenInteractedWith = false;
        }
        ItemPickupManager.Instance.OnChoiceMade.RemoveListener(ProcessPurchase);
    }

    public void setItemInfo(ItemBase newItemInfo)
    {
        itemInfo = null; //Break old thread running animation
        itemInfo = newItemInfo;
        //Update visual representation here (e.g. icon, name, price text)
        itemIconRenderer.sprite = itemInfo.ItemIcon;
        priceText.text = $"{itemInfo.price}$";
        if(!animating) StartCoroutine(AnimateItemIcon());
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            ShowPopUp($"'E' to buy {itemInfo.itemName}");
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