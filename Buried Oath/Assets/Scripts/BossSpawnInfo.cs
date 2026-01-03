using System;
using System.Globalization;
using UnityEngine;

[Serializable]
public class BossSpawnInfo
{
    public Transform bossSpawnlocalization;
    public GameObject bossPrefab;
    public GameObject boss = null;
    public bool isDefeated = false;
    public ObjectIdentifier WoL;
}
