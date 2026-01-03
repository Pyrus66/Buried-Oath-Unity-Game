using UnityEngine;

[System.Serializable]
public class PlayerStatsData
{

    public float maxHealthPoints;
    public float maxStaminaPoints;
    public float healthPoints;
    public float staminaPoints;
    public int souls;
    public int level;

    public PlayerStatsData(PlayerStats playerStats)
    {
        maxHealthPoints = playerStats.MaxHealthPoints;
        maxStaminaPoints = playerStats.MaxStaminaPoints;
        healthPoints = playerStats.HealthPoints;
        staminaPoints = playerStats.StaminaPoints;
        souls = playerStats.Souls;
        level = playerStats.Level;
    }
}
