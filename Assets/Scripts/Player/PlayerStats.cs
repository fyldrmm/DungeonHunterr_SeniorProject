using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    [Header("Base Stats")]
    public float moveSpeed = 5f;
    public int damage = 20;
    public int maxHp = 100;

    [Header("Current State")]
    public int currentHp;
    public int gold = 500;

    [Header("Unlockables")]
    public bool hasAura = false;
    public int auraLevel = 0; 

    public bool hasFlametrail = false;
    public int flametrailLevel = 0; 
    
    public int damageLevel = 0;
    public int hpLevel = 0;

    public static PlayerStats Instance;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            
            // Load data immediately on startup
            SaveManager.LoadGame();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void AddGold(int amount)
    {
        gold += amount;
        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateGold(gold);
        }
    }
}