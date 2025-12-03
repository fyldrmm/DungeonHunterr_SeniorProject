using UnityEngine;

public class FlametrailController : MonoBehaviour
{
    [Header("Settings")]
    public GameObject firePoolPrefab;
    public float spawnRate = 0.2f;   
    
    private float timer;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        
        if (rb == null)
        {
            Debug.LogError("FlametrailController: No Rigidbody2D on Player");
        }
    }

    void Update()
    {
        if (rb == null) return;

        // check if we own it
        if (PlayerStats.Instance == null || !PlayerStats.Instance.hasFlametrail) return;

        if (rb.linearVelocity.magnitude > 0.1f)
        {
            timer += Time.deltaTime;
            if (timer >= spawnRate)
            {
                SpawnFire();
                timer = 0;
            }
        }
    }

    void SpawnFire()
    {
        if (firePoolPrefab != null)
        {
            // Spawn where the player is
            GameObject pool = Instantiate(firePoolPrefab, transform.position, Quaternion.identity);
            
            // Pass the current level to the new fire object
            FirePoolBehavior logic = pool.GetComponent<FirePoolBehavior>();
            if (logic != null)
            {
                logic.Setup(PlayerStats.Instance.flametrailLevel);
            }
        }
    }
}