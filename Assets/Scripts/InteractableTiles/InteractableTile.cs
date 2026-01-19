using TMPro;
using UnityEngine;

public class InteractableTile : MonoBehaviour
{
    BoxCollider2D boxCollider;
    protected bool hasBeenInteractedWith = false;

    
    private void Awake() {
        boxCollider = GetComponent<BoxCollider2D>();
        if(boxCollider == null)
        {
            Debug.LogError($"InteractableTile ({this.gameObject.name}) at " + transform.position + " is missing a BoxCollider2D component.");
        }
    }
    public virtual void OnPlayerInteract()
    {
        if(hasBeenInteractedWith) return;
        Debug.Log("Interacted with tile at position: " + transform.position);
        
    }

    protected void ShowPopUp(string message)
    {
        //Spawn to the top left of the tile
        PopupManager.Instance.ShowStaticPopUp(message, transform.position + new Vector3(-boxCollider.size.x, boxCollider.size.y, 0));
    }

    protected void HidePopUp()
    {
        PopupManager.Instance.DestroyLastPopup();
    }
}