using UnityEngine;

public class ProjectileBehavior : MonoBehaviour
{
    public float speed = 12f;
    public int damage = 10;
    public float lifeTime = 3f;
    
    public string targetTag = "Enemy"; 

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        transform.Translate(Vector2.right * speed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        // Only hit the intended target so enemy projectile and player projectile is not the same
        if (collision.CompareTag(targetTag))
        {
            // Check for Enemy Health
            EnemyHealth enemy = collision.GetComponent<EnemyHealth>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
                Destroy(gameObject);
                return;
            }

            // Check for player health
            PlayerHealth player = collision.GetComponent<PlayerHealth>();
            if (player != null)
            {
                player.TakeDamage(damage);
                Destroy(gameObject);
                return;
            }
        }
        // Destroy bullet on walls
        //else if (collision.CompareTag("Wall"))
       //{
        //    Destroy(gameObject);
        //}
        //needs walls
    }
}