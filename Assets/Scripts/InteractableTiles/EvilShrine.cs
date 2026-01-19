using UnityEngine;

public class EvilShrine : InteractableTile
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

        //Play SFX
        if(hasBeenInteractedWith)
        {
            SoundManager.Instance.PlayFailedAction();
            return;
        }

        //50% Quadruple a random stat - 50% Halve a random stat
        float roll = Random.value;
        if(roll <= 0.5f)
        {
            SoundManager.Instance.PlaySuccessAction();
            AttributeType duplicatedStat = PlayerStats.Instance.QuadrupleRandomStat();
            PopupManager.Instance.CreatePopup($"Your {PlayerStats.GetAttributeName(duplicatedStat)} has been quadrupled!", this.transform.position, Color.green, 4f);
        } else
        {
            SoundManager.Instance.PlayFailedAction();
            AttributeType duplicatedStat = PlayerStats.Instance.HalveRandomStat();
            PopupManager.Instance.CreatePopup($"Your {PlayerStats.GetAttributeName(duplicatedStat)} has been halved!", this.transform.position, Color.red, 4f);
        }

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
