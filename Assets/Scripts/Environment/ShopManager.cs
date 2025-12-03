using UnityEngine;
using UnityEngine.UI;

public class ShopManager : MonoBehaviour
{
    [Header("UI References")]
    public GameObject shopPanel;
    public GameObject upgradesTab;
    public GameObject itemsTab;
    public Text goldText;

    [Header("Button Text Refs)")]
    public Text auraUpgradeText;
    public Text flameUpgradeText;

    void Start()
    {
        ShowUpgradesTab();
        UpdateUI();
    }

    public void ToggleShop()
    {
        shopPanel.SetActive(!shopPanel.activeSelf);
        if (shopPanel.activeSelf)
        {
            ShowUpgradesTab();
            UpdateUI();
        }
    }

    public void ShowUpgradesTab()
    {
        upgradesTab.SetActive(true);
        itemsTab.SetActive(false);
    }

    public void ShowItemsTab()
    {
        upgradesTab.SetActive(false);
        itemsTab.SetActive(true);
    }

    void UpdateUI()
    {
        if (PlayerStats.Instance != null && goldText != null)
        {
            goldText.text = "Gold: " + PlayerStats.Instance.gold;
        }
    }


    public void BuyDamageUpgrade()
    {
        if (TrySpendGold(50))
        {
            PlayerStats.Instance.damage += 5;
            PlayerStats.Instance.damageLevel++;
            Debug.Log("Damage Upgraded!");
        }
    }

    public void BuyHPUpgrade()
    {
        if (TrySpendGold(50))
        {
            PlayerStats.Instance.maxHp += 20;
            PlayerStats.Instance.currentHp = PlayerStats.Instance.maxHp;
            PlayerStats.Instance.hpLevel++;
            Debug.Log("HP Upgraded!");
        }
    }

    public void UpgradeAura()
    {
        int cost = 100; 
        
        if (PlayerStats.Instance.hasAura && PlayerStats.Instance.auraLevel < 5)
        {
            if (TrySpendGold(cost))
            {
                PlayerStats.Instance.auraLevel++;
                Debug.Log("Aura Upgraded to Level " + PlayerStats.Instance.auraLevel);
            }
        }
        else
        {
            Debug.Log("Unlock Aura first or Max Level reached!");
        }
    }

    public void UpgradeFlametrail()
    {
        int cost = 100;

        if (PlayerStats.Instance.hasFlametrail && PlayerStats.Instance.flametrailLevel < 5)
        {
            if (TrySpendGold(cost))
            {
                PlayerStats.Instance.flametrailLevel++;
                Debug.Log("Flametrail Upgraded to Level " + PlayerStats.Instance.flametrailLevel);
            }
        }
        else
        {
            Debug.Log("Unlock Flametrail first or Max Level reached");
        }
    }

    // --- ITEM TAB FUNCTIONS ---

    public void BuyAuraItem()
    {
        if (!PlayerStats.Instance.hasAura && TrySpendGold(100))
        {
            PlayerStats.Instance.hasAura = true;
            PlayerStats.Instance.auraLevel = 0; 
            Debug.Log("Aura Unlocked!");
        }
    }

    public void BuyFlametrailItem()
    {
        if (!PlayerStats.Instance.hasFlametrail && TrySpendGold(100))
        {
            PlayerStats.Instance.hasFlametrail = true;
            PlayerStats.Instance.flametrailLevel = 0; 
            Debug.Log("Flametrail Unlocked!");
        }
    }

    bool TrySpendGold(int amount)
    {
        if (PlayerStats.Instance.gold >= amount)
        {
            PlayerStats.Instance.gold -= amount;
            UpdateUI();
            return true;
        }
        Debug.Log("Not enough gold");
        return false;
    }
}