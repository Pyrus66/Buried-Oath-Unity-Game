using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class GameData
{
    public float gameTime;
    public PlayerData playerData; 
    public List<EnemyData> enemies; 
    public List<WallOfLightData> wallsOfLight;

    public GameData()
    {
        enemies = new();
        wallsOfLight = new();
        gameTime = 0;
    }
}
[Serializable]
public class PlayerData
{
    public TransformData transformData;              
    public PlayerStatsData playerStatsData;
    public int playerDeathsCount;
    public string idBonfire;

    public PlayerData()
    {
        transformData = null;
        playerStatsData = null;
        playerDeathsCount = 0;
    }
}
[Serializable]
public class EnemyData
{
    public TransformData transformData; 
    public EnemyStats enemyStats;
}

[Serializable]
public class WallOfLightData
{
    public string wallID;
    public bool isActive;
}
