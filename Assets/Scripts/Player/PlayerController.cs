using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Dash Settings")]
    public float dashSpeed = 15f;
    public float dashDuration = 0.2f; // 0.2 seconds
    public float dashCooldown = 0.75f;

    [SerializeField] private Animator _animator;

    private Rigidbody2D rb;
    private Vector2 moveInput;
    
    // Dash 
    private bool isDashing = false;
    private float dashTimer;
    private float dashCooldownTimer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Input Processing
        float mx = Input.GetAxisRaw("Horizontal"); // A/D or Left/Right
        float my = Input.GetAxisRaw("Vertical");   // W/S or Up/Down
        moveInput = new Vector2(mx, my).normalized;

        // Animation conditions
        if (mx !=0 || my !=0)
        {
            _animator.SetBool("isRunning", true);  
        }
        else
        {
            _animator.SetBool("isRunning", false);
        }
        
        // Dash Input
        if (Input.GetKeyDown(KeyCode.Space) && dashCooldownTimer <= 0 && moveInput != Vector2.zero)
        {
            StartDash();
        }

        // Cooldown Management
        if (dashCooldownTimer > 0)
        {
            dashCooldownTimer -= Time.deltaTime;
        }

        if (mx > 0)
        {
        transform.localScale = new Vector3(6f, 6f, 1);   // facing right
        }
        else if (mx < 0)
        {
        transform.localScale = new Vector3(-6f, 6f, 1);  // facing left
        }

    }

    void FixedUpdate()
    {
        // Physics Movement
        if (isDashing)
        {
            // Dash movement
            rb.linearVelocity = moveInput * dashSpeed;
            
            dashTimer -= Time.fixedDeltaTime;
            if (dashTimer <= 0)
            {
                isDashing = false;
            }
        }
        else
        {
            // Normal movement
            float currentSpeed = PlayerStats.Instance != null ? PlayerStats.Instance.moveSpeed : 5f;
            rb.linearVelocity = moveInput * currentSpeed;
        }
    }

    void StartDash()
    {
        isDashing = true;
        dashTimer = dashDuration;
        dashCooldownTimer = dashCooldown;

        if (SoundManager.Instance != null && SoundManager.Instance.playerDash != null)
        {
            SoundManager.Instance.PlaySound(SoundManager.Instance.playerDash);
        }
    }

 
}