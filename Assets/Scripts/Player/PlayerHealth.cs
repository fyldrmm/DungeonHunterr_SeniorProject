using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    public static PlayerHealth Instance;

    void Awake()
    {
        Instance = this;
    }

    public int maxHp = 100;
    public int currentHp;

    void Start()
    {
        if (PlayerStats.Instance != null)
        {
            maxHp = PlayerStats.Instance.maxHp;
        }
        currentHp = maxHp;

        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateHealth(currentHp, maxHp);
        }
    }

    public void TakeDamage(int damage)
    {
        currentHp -= damage;
        
        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateHealth(currentHp, maxHp);
        }

        if (currentHp <= 0)
        {
            Die();
        }
    }

    // Called by the Shrine
    public void HealFull()
    {
        currentHp = maxHp;
        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateHealth(currentHp, maxHp);
        }
    }

    void Die()
    {
        SaveManager.SaveGame();

        // Save gold before destroying
        SceneManager.LoadScene("DeathScene");
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            TakeDamage(1);
        }

    }
    
}