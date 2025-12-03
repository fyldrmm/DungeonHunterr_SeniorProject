using UnityEngine;

public enum EnemyType { Pawn, Shooter, Tank }

public class EnemyAI : MonoBehaviour
{
    [Header("Type Settings")]
    public EnemyType enemyType = EnemyType.Pawn;
    
    [Header("Movement")]
    public float moveSpeed = 3f;
    public float stopDistance = 5f; // For Shooter
    public float retreatDistance = 3f; // For Shooter

    [Header("Shooting (Shooter Only)")]
    public GameObject projectilePrefab;
    public float fireRate = 2f;
    private float fireTimer;

    private Transform player;
    private Rigidbody2D rb;

    private SpriteRenderer sr; 

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
    }

        void Update()
    {
        if (player == null) return;

        if (player.position.x < transform.position.x)
        {

            if (sr != null) sr.flipX = true;
        }
        else
        {
 
            if (sr != null) sr.flipX = false;
        }

        if (enemyType == EnemyType.Shooter)
        {
            if (Time.time > fireTimer)
            {
                fireTimer = Time.time + fireRate;
                Shoot();
            }
        }
    }

    void FixedUpdate()
    {
        if (player == null) return;

        float dist = Vector2.Distance(transform.position, player.position);

        if (enemyType == EnemyType.Pawn || enemyType == EnemyType.Tank)
        {
            ChasePlayer();
        }
        else if (enemyType == EnemyType.Shooter)
        {
            HandleShooter(dist);
        }
    }

    void ChasePlayer()
    {
        Vector2 dir = (player.position - transform.position).normalized;
        rb.MovePosition(rb.position + dir * moveSpeed * Time.fixedDeltaTime);
    }

    void HandleShooter(float dist)
    {
        Vector2 dir = (player.position - transform.position).normalized;

        // Kiting Logic
        if (dist > stopDistance)
        {
            // Too far move closer
            rb.MovePosition(rb.position + dir * moveSpeed * Time.fixedDeltaTime);
        }
        else if (dist < retreatDistance)
        {
            // Too close run away
            rb.MovePosition(rb.position - dir * moveSpeed * Time.fixedDeltaTime);
        }
        else
        {
            // Perfect range stand still
            rb.linearVelocity = Vector2.zero;
        }

        // Shooting Logic
        if (Time.time > fireTimer)
        {
            fireTimer = Time.time + fireRate;
            Shoot();
        }
    }

    void Shoot()
    {
        if (projectilePrefab != null)
        {
            GameObject bullet = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
            
            // Aim at player
            Vector2 dir = player.position - transform.position;
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            bullet.transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        }
    }
}