using UnityEngine;
using System.IO;

public static class SaveManager
{
    // Path: C:/Users/[User]/AppData/LocalLow/[Company]/[Project]/savegame.json
    private static string savePath = Application.persistentDataPath + "/savegame.json";

    public static void SaveGame()
    {
        if (PlayerStats.Instance == null) return;

        // Pack data into the container
        SaveData data = new SaveData();
        data.gold = PlayerStats.Instance.gold;
        
        data.damage = PlayerStats.Instance.damage;
        data.maxHp = PlayerStats.Instance.maxHp;
        data.damageLevel = PlayerStats.Instance.damageLevel;
        data.hpLevel = PlayerStats.Instance.hpLevel;

        data.hasAura = PlayerStats.Instance.hasAura;
        data.auraLevel = PlayerStats.Instance.auraLevel;
        
        data.hasFlametrail = PlayerStats.Instance.hasFlametrail;
        data.flametrailLevel = PlayerStats.Instance.flametrailLevel;

        // Convert to JSON string
        string json = JsonUtility.ToJson(data, true); // 'true' makes it readable

        // Write to file
        File.WriteAllText(savePath, json);
        Debug.Log("Game Saved to: " + savePath);
    }

    public static void LoadGame()
    {
        if (!File.Exists(savePath))
        {
            Debug.Log("No Save File found.");
            return;
        }

        // Read string from file
        string json = File.ReadAllText(savePath);

        // Convert back to Class
        SaveData data = JsonUtility.FromJson<SaveData>(json);

        // Apply to PlayerStats
        if (PlayerStats.Instance != null)
        {
            PlayerStats.Instance.gold = data.gold;
            
            PlayerStats.Instance.damage = data.damage;
            PlayerStats.Instance.maxHp = data.maxHp;
            PlayerStats.Instance.damageLevel = data.damageLevel;
            PlayerStats.Instance.hpLevel = data.hpLevel;

            PlayerStats.Instance.hasAura = data.hasAura;
            PlayerStats.Instance.auraLevel = data.auraLevel;

            PlayerStats.Instance.hasFlametrail = data.hasFlametrail;
            PlayerStats.Instance.flametrailLevel = data.flametrailLevel;
            
            // Heal player on load so UI updates correctly
            PlayerStats.Instance.currentHp = PlayerStats.Instance.maxHp;
        }
        
        Debug.Log("Game Loaded!");
    }
    
    // Delete save for testing
    public static void DeleteSave()
    {
        if (File.Exists(savePath)) File.Delete(savePath);
    }
}