using UnityEngine;

public class AnvilTile : InteractableTile
{
    public override void OnPlayerInteract()
    {
        base.OnPlayerInteract();
        UseAnvil();
    }

    private void Start() {
        hasBeenInteractedWith = false;
    }

    private void UseAnvil()
    {
        
        if(hasBeenInteractedWith)
        {
            SoundManager.Instance.PlayFailedAction();
            return;
        }
        //Play SFX
        SoundManager.Instance.PlayAnvilHit();
        
        //Check if they have the broken sword
        if (PlayerInventory.Instance.HasBrokenSword())
        {
            PopupManager.Instance.CreatePopup($"You have fixed your weapon! It is now Excalibur!", this.transform.position, Color.white, 4f);
            PlayerInventory.Instance.UpgradeToExcalibur();
            hasBeenInteractedWith = true;
            
        } else
        {
            //Duplicate a random stat
            AttributeModification mod = PlayerStats.Instance.SmithWeapon();
            
            if (mod != null)
            {
                PopupManager.Instance.CreatePopup($"Your weapon has been upgraded! {PlayerStats.GetAttributeName(mod.attributeType)} has been duplicated.", this.transform.position, Color.yellow, 4f);
                hasBeenInteractedWith = true;
            }
            else
            {
                PopupManager.Instance.CreatePopup($"You need a weapon to smith!", this.transform.position, Color.red, 4f);
                SoundManager.Instance.PlayFailedAction();
            }
        }
        hasBeenInteractedWith = true;

    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if(hasBeenInteractedWith)
            {
                ShowPopUp("The anvil is broken.");
                return;
            } else
            {
                ShowPopUp("Press 'E' to smith...");
            }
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
