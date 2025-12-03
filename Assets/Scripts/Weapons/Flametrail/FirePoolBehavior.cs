using UnityEngine;

public class FirePoolBehavior : MonoBehaviour
{
    public int damage = 5;
    public float lifeTime = 2.5f;
    public float tickRate = 0.5f;
    
    private float damageTimer;

    void Start()
    {
        Destroy(gameObject, lifeTime); // Self destruct after duration
    }

    void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            damageTimer += Time.deltaTime;
            
            if (damageTimer >= tickRate)
            {
                EnemyHealth enemy = collision.GetComponent<EnemyHealth>();
                if (enemy != null)
                {
                    enemy.TakeDamage(damage);
                }
                damageTimer = 0;
            }
        }
    }

    public void Setup(int lvl)
    {
        // Base 5 + 1 per level
        damage = 5 + (lvl * 1);
        
        // Base 1.0 + 0.2 per level
        lifeTime = 1.0f + (lvl * 0.2f);
        
        Destroy(gameObject, lifeTime); // Reset destroy timer with new lifetime
    }
}