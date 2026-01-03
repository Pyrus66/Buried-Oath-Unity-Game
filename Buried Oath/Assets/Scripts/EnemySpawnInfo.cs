using System;
using UnityEngine;

[Serializable]
public class EnemySpawnInfo
{
    public Transform enemySpawnlocalization;
    public GameObject enemyPrefab;
    public GameObject enemy = null;
    public bool isDisposable = false;
    public bool isDefeated = false;
}
