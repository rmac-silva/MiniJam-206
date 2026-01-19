using UnityEngine;

public class PopupManager : MonoBehaviour
{
    [SerializeField] private GameObject popupPrefab;
    

    public static PopupManager Instance;
    
    private GameObject staticPopupInstance;

    public void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    /// <summary>
    /// Creates a UI popup at a specific world-space or screen-space position.
    /// </summary>
    public void CreatePopup(string message, Vector3 position, Color color, float duration = 1.0f, bool isWorldPosition = true)
    {
        // 1. Convert to Screen Space first
        // If it's a world object, we need to know where it is on the screen pixels
        Vector2 screenPoint = isWorldPosition ? (Vector2)Camera.main.WorldToScreenPoint(position) : (Vector2)position;

        // 2. Instantiate AS A CHILD of the canvas
        // UI must be inside the canvas hierarchy to render in Camera Space
        GameObject popupInstance = Instantiate(popupPrefab, this.transform);

        // 3. Convert Screen Space to the Canvas's Local Space
        RectTransform popupRect = popupInstance.GetComponent<RectTransform>();
        
        // This helper function handles the math for "Camera Space" canvases automatically
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(this.GetComponent<RectTransform>(), screenPoint, Camera.main, out Vector2 localPoint))
        {
            popupRect.anchoredPosition = localPoint;
        }

        Popup popupComponent = popupInstance.GetComponent<Popup>();
        if (popupComponent != null)
        {
            popupComponent.Setup(message, color, duration);
        }
    }

    public void ShowStaticPopUp(string message, Vector3 position)
    {

        if(staticPopupInstance != null)
        {
            DestroyLastPopup();
        }

        Debug.Log("Showing static popup: " + message);
        // 1. Convert to Screen Space first
        // If it's a world object, we need to know where it is on the screen pixels
        Vector2 screenPoint = (Vector2)Camera.main.WorldToScreenPoint(position);

        // 2. Instantiate AS A CHILD of the canvas
        // UI must be inside the canvas hierarchy to render in Camera Space
        staticPopupInstance = Instantiate(popupPrefab, this.transform);

        // 3. Convert Screen Space to the Canvas's Local Space
        RectTransform popupRect = staticPopupInstance.GetComponent<RectTransform>();
        
        // This helper function handles the math for "Camera Space" canvases automatically
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(this.GetComponent<RectTransform>(), screenPoint, Camera.main, out Vector2 localPoint))
        {
            popupRect.anchoredPosition = localPoint;
        }

        Popup popupComponent = staticPopupInstance.GetComponent<Popup>();
        if (popupComponent != null)
        {
            popupComponent.SetupStaticPopup(message, Color.white);
        }
    }

    public void DestroyLastPopup()
    {
        if(staticPopupInstance != null)
        {
            Popup popupComponent = staticPopupInstance.GetComponent<Popup>();
            if (popupComponent != null)
            {
                popupComponent.ManualDelete();
            }
            staticPopupInstance = null;
        }
    }
}
