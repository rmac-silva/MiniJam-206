using UnityEngine;

public class RicardoScript : MonoBehaviour
{
    [Header("Bobbing Animation")]
    [SerializeField] private float bobHeight = 0.1f;
    [SerializeField] private float bobSpeed = 3f;
    
    [Header("Popup Settings")]
    [SerializeField] private string popupText = "Hehehehe";
    [SerializeField] private float popupCooldown = 1.0f;
    [SerializeField] private Color popupColor = Color.white;

    private Vector3 startLocalPos;
    private float lastPopupTime;
    private BoxCollider2D boxCollider;

    void Start()
    {
        // Store the starting position to bob relative to it
        startLocalPos = transform.localPosition;
        
        // Initialize timer so he can talk immediately
        lastPopupTime = -popupCooldown;

        // Fetch the collider
        boxCollider = GetComponent<BoxCollider2D>();
        
        if (boxCollider != null && !boxCollider.isTrigger)
        {
            Debug.LogWarning($"{gameObject.name} collider is not set to 'Is Trigger'! Fixing now.");
            boxCollider.isTrigger = true;
        }
    }

    void Update()
    {
        // Perform smooth bobbing using a Sine wave
        float newY = startLocalPos.y + Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        transform.localPosition = new Vector3(startLocalPos.x, newY, startLocalPos.z);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Check if the entering object is the player and if the cooldown has passed
        if (other.CompareTag("Player"))
        {
            if (Time.time >= lastPopupTime + popupCooldown)
            {
                // Show the popup 1 unit above the sprite's head
                PopupManager.Instance.CreatePopup(popupText, transform.position + Vector3.up, popupColor, 1.0f, true);
                SoundManager.Instance.PlayShopkeeperSound();
                lastPopupTime = Time.time;
            }
        }
    }
}
