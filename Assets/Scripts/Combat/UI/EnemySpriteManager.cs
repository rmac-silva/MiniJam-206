using UnityEngine;
using UnityEngine.UI;

public class EnemySpriteManager : MonoBehaviour
{

    public static EnemySpriteManager Instance;    
    [SerializeField] private GameObject PopupLocation;

    private void Awake() {
        Instance = this;
    }

    public void SetEnemyCloseupSprite(GameObject spriteImage)
    {
        //Instatiate the enemy closeup sprite in the UI
        Instantiate(spriteImage, transform);
    }

    public void TogglePokemonHoverField(bool enabled)
    {
        GetComponent<Image>().enabled = enabled;
    }

    public void ClearEnemySprite()
    {
        //Destroy all child objects (there should only be one, the enemy sprite)
        foreach(Transform child in transform)
        {
            Destroy(child.gameObject);
        }
    }

    public Vector3 GetPopupLocation()
    {
        return PopupLocation.transform.position;
    }   
    
}
