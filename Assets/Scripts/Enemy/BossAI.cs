using UnityEngine;

public class BossAI : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 1f;
    
    [Header("Spiral Attack")]
    public GameObject projectilePrefab;
    public int numberOfProjectiles = 10; // How many bullets per ring
    public float fireRate = 0.5f;        // Time between rings
    public float rotationSpeed = 20f;    // Spin speed

    private Transform player;
    private Rigidbody2D rb;
    private float fireTimer;
    private float currentRotation;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
    }

    void FixedUpdate()
    {
        if (player == null) return;

        // Slow chase
        Vector2 dir = (player.position - transform.position).normalized;
        rb.MovePosition(rb.position + dir * moveSpeed * Time.fixedDeltaTime);
    }

    void Update()
    {
        // Spiral Attack
        fireTimer -= Time.deltaTime;
        if (fireTimer <= 0f)
        {
            FireSpiral();
            fireTimer = fireRate;
        }
        
        // Rotate the invisible firing point
        currentRotation += rotationSpeed * Time.deltaTime;
    }

    void FireSpiral()
    {
        if (projectilePrefab == null) return;

        float angleStep = 360f / numberOfProjectiles;

        for (int i = 0; i < numberOfProjectiles; i++)
        {
            // Calculate bullet direction
            float angle = currentRotation + (i * angleStep);
            
            // Math to convert angle to Vector2 direction
            float rad = angle * Mathf.Deg2Rad;
            Vector2 dir = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));

            // Spawn Bullet
            GameObject bullet = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
            
            // Set Rotation of bullet to face outward
            bullet.transform.rotation = Quaternion.Euler(0, 0, angle);
        }
    }
}