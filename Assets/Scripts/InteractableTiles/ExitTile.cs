using UnityEngine;

public class ExitTile : InteractableTile
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    public override void OnPlayerInteract()
    {
        base.OnPlayerInteract();
        FloorManager.Instance.AdvanceToNextFloor();
        HidePopUp();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            //Notify the level manager to end the level
            ShowPopUp("Press 'E' to descend");
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            HidePopUp();
        }
    }
}
