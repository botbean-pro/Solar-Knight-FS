using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 8f;
    public float jumpPower = 16f;

    public Transform groundCheck;
    public LayerMask groundLayer;
    public Transform sprite;

    private Rigidbody2D rb;
    private Animator animator;

    private float horizontal;
    private bool isGrounded;
    private float baseScaleX;
    private bool jumpRequested;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        baseScaleX = sprite.localScale.x;

        if (rb == null)
            Debug.LogError(" Rigidbody2D missing on " + gameObject.name);
        else
            Debug.Log(" Rigidbody2D found");

        if (animator == null)
            Debug.LogError(" Animator missing on " + gameObject.name);
        else
            Debug.Log(" Animator found");

        if (sprite == null)
            Debug.LogError(" Sprite Transform not assigned in Inspector");
        else
            Debug.Log(" Sprite assigned: " + sprite.name);

        if (groundCheck == null)
            Debug.LogError(" GroundCheck Transform not assigned in Inspector");
        else
            Debug.Log(" GroundCheck assigned at position: " + groundCheck.position);

        if (groundLayer.value == 0)
            Debug.LogError(" GroundLayer is not set in Inspector — isGrounded will ALWAYS be false!");
        else
            Debug.Log("GroundLayer is set (layer mask value: " + groundLayer.value + ")");
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null)
        {
            Debug.LogError(" Keyboard.current is NULL - Input System may not be set up correctly");
            return;
        }

        horizontal = 0;
        if (kb.aKey.isPressed) horizontal = -1;
        if (kb.dKey.isPressed) horizontal = 1;

        
        if (horizontal > 0)
            sprite.localScale = new Vector3(Mathf.Abs(baseScaleX), sprite.localScale.y, 1);
        else if (horizontal < 0)
            sprite.localScale = new Vector3(-Mathf.Abs(baseScaleX), sprite.localScale.y, 1);

        
        if (kb.spaceKey.wasPressedThisFrame || kb.wKey.wasPressedThisFrame)
        {
            jumpRequested = true;
            Debug.Log(" Jump requested | isGrounded at this moment: " + isGrounded);
        }

        animator.SetFloat("Speed", Mathf.Abs(horizontal));
    }

    void FixedUpdate()
    {
        transform.localScale = Vector3.one;

        
        bool wasGrounded = isGrounded;
        isGrounded = Physics2D.OverlapBox(groundCheck.position, new Vector2(0.5f, 0.05f), 0f, groundLayer);

        if (isGrounded != wasGrounded)
        {
            if (isGrounded)
                Debug.Log(" Landed - now GROUNDED");
            else
                Debug.Log(" Left ground - now AIRBORNE");
        }

        
        rb.linearVelocity = new Vector2(horizontal * moveSpeed, rb.linearVelocity.y);

        
        if (jumpRequested)
        {
            if (isGrounded)
            {
                Debug.Log(" JUMPING - velocity set to: " + jumpPower);
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpPower);
            }
            else
            {
                Debug.LogWarning(" Jump requested but NOT grounded - jump blocked");
                Debug.Log("   GroundCheck position: " + groundCheck.position);
                Debug.Log("   GroundLayer mask: " + groundLayer.value + ")");
            }
            jumpRequested = false;
        }
    }

    void OnDrawGizmos()
    {
        if (groundCheck != null)
        {
            
            Gizmos.color = isGrounded ? Color.green : Color.red;
            Gizmos.DrawWireCube(groundCheck.position, new Vector3(0.5f, 0.05f, 0f));
        }
    }
}