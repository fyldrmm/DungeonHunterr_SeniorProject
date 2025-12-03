using UnityEngine;

public class WeaponController : MonoBehaviour
{
    [Header("Weapon Settings")]
    public GameObject projectilePrefab;
    public float fireRate = 0.5f; // Time between shots
    public float range = 10f;
    
    private float fireTimer;

    void Update()
    {
        fireTimer -= Time.deltaTime;

        if (fireTimer <= 0f)
        {
            GameObject nearestEnemy = FindNearestEnemy();
            if (nearestEnemy != null)
            {
                Shoot(nearestEnemy);
                fireTimer = fireRate;
            }
        }
    }

    GameObject FindNearestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        GameObject nearest = null;
        float minDistance = Mathf.Infinity;
        Vector2 currentPos = transform.position;

        foreach (GameObject enemy in enemies)
        {
            float dist = Vector2.Distance(currentPos, enemy.transform.position);
            if (dist < minDistance && dist <= range)
            {
                nearest = enemy;
                minDistance = dist;
            }
        }
        return nearest;
    }

    void Shoot(GameObject target)
    {
        // Play sound
        if (SoundManager.Instance != null && SoundManager.Instance.playerShoot != null)
        {
            SoundManager.Instance.PlaySound(SoundManager.Instance.playerShoot);
        }

        // Spawn the bullet at player's position
        GameObject bullet = Instantiate(projectilePrefab, transform.position, Quaternion.identity);

        Vector2 dir = target.transform.position - transform.position;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        bullet.transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
    }
    
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, range);
    }
}