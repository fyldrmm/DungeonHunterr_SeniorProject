using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public int maxHp = 50;
    private int currentHp;
    private bool isDead = false;
    public bool isBoss = false;

    void Start()
    {
        currentHp = maxHp;
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return; // Ignore damage if already dead

        currentHp -= damage;

        if (isBoss && UIManager.Instance != null)
        {
            UIManager.Instance.UpdateBossHealth(currentHp);
        }
        
        if (currentHp <= 0)
        {
            Die();
        }
    }

        void Die()
    {

        if (isDead) return; 
        isDead = true;

        // Give Gold
        if (PlayerStats.Instance != null)
        {
            // If the it isn't the boss who died, give 10 gold
            int goldReward = isBoss ? 500 : 10;
            PlayerStats.Instance.AddGold(goldReward); 
        }

        // Play Death Sound
        if (SoundManager.Instance != null && SoundManager.Instance.enemyDie != null)
        {
            SoundManager.Instance.PlaySound(SoundManager.Instance.enemyDie);
        }

        // Notify Manager
        WaveManager manager = FindFirstObjectByType<WaveManager>();
        if (manager != null) manager.EnemyDied();

        if (isBoss)
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene("VictoryScene");

            SaveManager.SaveGame();
        }

        Destroy(gameObject);
    }
}