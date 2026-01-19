using UnityEngine;

public class ShrineTile : InteractableTile
{
    private void Start() {
        hasBeenInteractedWith = false;
    }

    public override void OnPlayerInteract()
    {
        base.OnPlayerInteract();
        UseShrine();
    }
    public void UseShrine()
    {   

        if(hasBeenInteractedWith)
        {
            SoundManager.Instance.PlayFailedAction();
            return;
        }
        //Play success SFX
        SoundManager.Instance.PlaySuccessAction();

        Debug.Log("Player used shrine at position: " + transform.position);
        //Implement shrine effects here (e.g., heal player, grant buffs, etc.)
        PlayerStats.Instance.Heal(PlayerStats.Instance.MaxHealth);
        Debug.Log("Player healed 50% health using shrine.");
        PopupManager.Instance.CreatePopup($"You feel rejuvenated! +50% Health", PlayerStats.Instance.transform.position, Color.white, 2f);

        hasBeenInteractedWith = true;
        HidePopUp();
        ShowPopUp("The shrine is expended.");
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if(hasBeenInteractedWith)
            {
                ShowPopUp("The shrine is expended.");
                return;
            } else
            {
                ShowPopUp("Press 'E' to touch...");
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
