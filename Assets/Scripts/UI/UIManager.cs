using UnityEngine;
using UnityEngine.UI; 

public class UIManager : MonoBehaviour
{
    public Slider healthBar;
    public Text goldText;
    public static UIManager Instance;
    public Slider bossHealthBar;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        // If PlayerStats exists, update UI immediately
        if (PlayerStats.Instance != null)
        {
            UpdateGold(PlayerStats.Instance.gold);
            UpdateHealth(PlayerStats.Instance.currentHp, PlayerStats.Instance.maxHp);
        }
    }

    public void UpdateHealth(int current, int max)
    {
        if (healthBar != null)
        {
            healthBar.maxValue = max;
            healthBar.value = current;
        }
    }

    public void UpdateGold(int amount)
    {
        if (goldText != null)
        {
            goldText.text = "Gold: " + amount;
        }
    }

    public void ToggleBossHealth(bool active, int maxHp = 100)
    {
        if (bossHealthBar != null)
        {
            bossHealthBar.gameObject.SetActive(active);
            bossHealthBar.maxValue = maxHp;
            bossHealthBar.value = maxHp;
        }
    }

    public void UpdateBossHealth(int currentHp)
    {
        if (bossHealthBar != null)
        {
            bossHealthBar.value = currentHp;
        }
    }
}