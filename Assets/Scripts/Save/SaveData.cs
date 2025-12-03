using System;

[Serializable]
public class SaveData
{
    // Economy
    public int gold;

    // Base Stats
    public int damage;
    public int maxHp;
    public int damageLevel;
    public int hpLevel;

    // Weapon Unlocks & Levels
    public bool hasAura;
    public int auraLevel;
    
    public bool hasFlametrail;
    public int flametrailLevel;
}