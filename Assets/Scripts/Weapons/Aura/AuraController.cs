using UnityEngine;

public class AuraController : MonoBehaviour
{
    public int damagePerTick = 5;
    public float tickRate = 0.5f; // Damage every 0.5 seconds
    
    private float timer;

    void Update()
    {
        // Check if whe have it
        if (PlayerStats.Instance == null || !PlayerStats.Instance.hasAura) 
        {
            // Hide if we don't have it
            GetComponent<SpriteRenderer>().enabled = false;
            return; 
        }

        // Show if we have it
        GetComponent<SpriteRenderer>().enabled = true;

        timer += Time.deltaTime;
    }

    void OnTriggerStay2D(Collider2D collision)
    {
        if (PlayerStats.Instance == null || !PlayerStats.Instance.hasAura) return;

        if (collision.CompareTag("Enemy") && timer >= tickRate)
        {
            int currentDamage = 15 + (PlayerStats.Instance.auraLevel * 2);
            
            EnemyHealth enemy = collision.GetComponent<EnemyHealth>();
            if (enemy != null) enemy.TakeDamage(currentDamage);
            timer = 0;
        }
    }
}