
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerController : MonoBehaviour
{

    [Header("Assets For Directions")]
    [SerializeField] private Sprite verticalSprite;
    [SerializeField] private Sprite verticalSpriteShirt;
    [SerializeField] private Sprite verticalSpriteHair;
    [SerializeField] private Sprite horizontalSprite;
    [SerializeField] private Sprite horizontalSpriteShirt;
    [SerializeField] private Sprite horizontalSpriteHair;

    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private SpriteRenderer shirtSpriteRenderer;
    [SerializeField] private SpriteRenderer hairSpriteRenderer;

    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private LayerMask wallLayer;
    [SerializeField] private float wallCheckDistance = 0.5f;
    private Vector2 lastMoveDirection = Vector2.zero;

    [Header("Animation")]
    private bool animatingFlip = false;
    private bool walking = false;
    private GameObject playerModelObj;
    [SerializeField] private float walkingAnimationSpeed = 0.2f;
    [Header("Interaction")]
    private InteractableTile currentInteractableTile;
    [SerializeField]private GameObject interactButtonUI;


    private void Awake()
    {

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform.position = new Vector3(0, 0, -1f); //Ensure player is above terrain but below tiles
        playerModelObj = spriteRenderer.gameObject;
        StartCoroutine(PlayWalkingAnimation());
    }

    // Update is called once per frame
    void Update()
    {
        if (!BattleManager.Instance.IsInBattle && !ItemPickupManager.Instance.IsOpen && !LevelUpOptionGenerator.Instance.IsOpen && !LoadingScreenManager.Instance.IsLoading)
        {
            ProcessKeyInputs();
        } else
        {
            walking = false;
        }


        if (currentInteractableTile != null && !ItemPickupManager.Instance.IsOpen && !LoadingScreenManager.Instance.IsLoading)
        {
            
            if (Input.GetKeyDown(KeyCode.E))
            {
                // Debug.Log("Interacting with tile at position: " + currentInteractableTile.transform.position);
                currentInteractableTile.OnPlayerInteract();
            }
        } else
        {
            // Debug.Log($"Cant interact because: currentInteractableTile is {(currentInteractableTile == null ? "null" : "not null")}, ItemPickupManager is {(ItemPickupManager.Instance.IsOpen ? "open" : "closed")}");
        }
    }

    private IEnumerator PlayFlipAnimation()
    {
        animatingFlip = true;
        //Flip the sprite vertically for a brief moment to simulate a flip
        spriteRenderer.sprite = verticalSprite;
        shirtSpriteRenderer.sprite = verticalSpriteShirt;
        hairSpriteRenderer.sprite = verticalSpriteHair;
        //Move slightly up
        playerModelObj.transform.Translate(Vector3.up * 0.1f);
        yield return new WaitForSeconds(0.1f);
        spriteRenderer.sprite = horizontalSprite;
        //Move slightly down
        playerModelObj.transform.Translate(Vector3.down * 0.1f);
        animatingFlip = false;
    }

    private IEnumerator PlayWalkingAnimation()
    {

        //Animate walking by slightly moving the sprite up and down
        
        
        float elapsedTime = 0f;
        while(true)
        {
            
                while (elapsedTime < walkingAnimationSpeed && walking)
            {

                //Play walking sound at start of walk cycle
                if (elapsedTime == 0f)
                {
                    SoundManager.Instance.PlayWalk();
                }

                float yOffset = Mathf.Sin((elapsedTime / walkingAnimationSpeed) * Mathf.PI) * 0.05f; //Sine wave for smooth up and down
                //Translate the player model up and down
                playerModelObj.transform.localPosition = new Vector3(0f, yOffset, 0f);
                elapsedTime += Time.deltaTime;


                yield return null;
            }

            yield return null;

            
            elapsedTime = 0f;
        }
    }

    

    bool CheckForWalls(Vector2 direction)
    {


        // Send off raycasts in walking direction


        RaycastHit2D hit = Physics2D.BoxCast(transform.position, new Vector2(0.4f, 0.4f), 0f, direction, wallCheckDistance, wallLayer);

        if (hit.collider != null)
        {
            return true; //Collision detected
        }

        return false;//No collision
    }

    void ProcessKeyInputs()
    {
        
        Vector2 moveDirection = Vector2.zero;

        walking = false;

        if (Input.GetKey(KeyCode.W) && CheckForWalls(Vector2.up) == false)
        {
            moveDirection += Vector2.up;
            if(!animatingFlip) spriteRenderer.sprite = verticalSprite;
            if(!animatingFlip) shirtSpriteRenderer.sprite = verticalSpriteShirt;
            if(!animatingFlip) hairSpriteRenderer.sprite = verticalSpriteHair;
            walking = true;

        }

        if (Input.GetKey(KeyCode.S) && CheckForWalls(Vector2.down) == false)
        {
            moveDirection += Vector2.down;
            if(!animatingFlip) spriteRenderer.sprite = verticalSprite;
            if(!animatingFlip) shirtSpriteRenderer.sprite = verticalSpriteShirt;
            if(!animatingFlip) hairSpriteRenderer.sprite = verticalSpriteHair;
            walking = true;
        }
        if (Input.GetKey(KeyCode.D) && CheckForWalls(Vector2.right) == false)
        {
            moveDirection += Vector2.right;
            if(!animatingFlip)  spriteRenderer.sprite = horizontalSprite;
            if(!animatingFlip)  shirtSpriteRenderer.sprite = horizontalSpriteShirt;
            if(!animatingFlip)  hairSpriteRenderer.sprite = horizontalSpriteHair;
            spriteRenderer.flipX = false;
            walking = true;

        }
        if (Input.GetKey(KeyCode.A) && CheckForWalls(Vector2.left) == false)
        {
            moveDirection += Vector2.left;
            if(!animatingFlip)  spriteRenderer.sprite = horizontalSprite;
            if(!animatingFlip)  shirtSpriteRenderer.sprite = horizontalSpriteShirt;
            if(!animatingFlip)  hairSpriteRenderer.sprite = horizontalSpriteHair;
            spriteRenderer.flipX = true;
            walking = true;
        }



        //Move the sprite
        transform.position = new Vector3(transform.position.x, transform.position.y, -1f); //Ensure player stays above terrain but below tiles
        transform.Translate(moveDirection.normalized * moveSpeed * Time.deltaTime);

        //If the changed from walking left to right or right to left, play flip animation
        if ( (moveDirection.x > 0 && lastMoveDirection.x < 0) || (moveDirection.x < 0 && lastMoveDirection.x > 0) && !animatingFlip)
        {
            StartCoroutine(PlayFlipAnimation());
        }

        //Save last move direction for flipping purposes
        if (moveDirection != Vector2.zero)
        {
            lastMoveDirection = moveDirection;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Collided with " + collision.gameObject.name);
        if (collision.gameObject.CompareTag("Interactable"))
        {
            currentInteractableTile = collision.gameObject.GetComponent<InteractableTile>();
        }
    }
    
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Interactable"))
        {
            currentInteractableTile = null;
        }
    }


}
