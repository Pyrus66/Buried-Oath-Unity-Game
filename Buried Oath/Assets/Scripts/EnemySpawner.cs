using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] List<EnemySpawnInfo> spawnsEnemies;
    [SerializeField] List<BossSpawnInfo> spawnsBosses;

    public static EnemySpawner Instance;
    GameController gameControllerScript;

    int bossCount;
    public int BossCount
    { 
        get 
        { 
            return bossCount; 
        } 
        set
        {
            bossCount = value;
            if( gameControllerScript != null &&
                bossCount == 0)
            {
                gameControllerScript.EndGame();
            }
        }
    }
    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }
    void Start()
    {
        BossCount = spawnsBosses.FindAll(x => x.isDefeated == false).Count();
        gameControllerScript = GameController.Instance;
        //SpawnEnemy(); 
    }
    public void SpawnEnemy()
    {
        foreach (EnemySpawnInfo tmp in spawnsEnemies)
        {
            if (tmp.enemyPrefab == null)
            {
                Debug.LogError("Missing enemyPrefab!");
                continue;
            }

            if (tmp.enemySpawnlocalization == null)
            {
                Debug.LogError("Missing enemySpawnlocalization!");
                continue;
            }


            if (tmp.isDefeated && tmp.isDisposable)
            {
                continue;
            }

            if (tmp.enemy == null)
            {
                tmp.enemy = Instantiate(tmp.enemyPrefab, tmp.enemySpawnlocalization);
                if (!tmp.enemy.TryGetComponent<ObjectIdentifier>(out ObjectIdentifier OI))
                {
                    Debug.LogError("Enemy doesn't hasve script ObjectIdentifier!");
                }
                OI.objectID = "Enem#" + spawnsEnemies.IndexOf(tmp);
                OI.objectType = ObjectType.Enemy;
            }
            else
            {
                tmp.enemy.SetActive(false);
                tmp.isDefeated = false;
                if (tmp.enemy.TryGetComponent<Enemy>(out Enemy enemy))
                {
                    enemy.enemyStats.Revive();
                }
                tmp.enemy.transform.SetPositionAndRotation(tmp.enemySpawnlocalization.transform.position, tmp.enemySpawnlocalization.rotation);
                enemy.AggroOnTarget = false;
                tmp.enemy.SetActive(true);
            }
        }
        if (spawnsBosses.Any(x => x.boss != null))
        {
            foreach(BossSpawnInfo tmp in spawnsBosses.FindAll(x => x.boss != null))
            {
                gameControllerScript.GetGameObjectByID(tmp.WoL.objectID).GetComponent<InteractableWallOfLight>().ResetWall();
                Destroy(tmp.boss);
                tmp.boss = null;
            }
        }
    }
    public void SpawnBoss(string WoLid)
    {
        List<BossSpawnInfo> bSITMP = spawnsBosses.FindAll(x => x.WoL.objectID == WoLid);
        foreach (BossSpawnInfo tmp in bSITMP)
        {

            if (tmp.bossPrefab == null)
            {
                Debug.LogError("Missing bossPrefab!");
                continue;
            }

            if (tmp.bossSpawnlocalization == null)
            {
                Debug.LogError("Missing bossSpawnlocalization!");
                continue;
            }

            if (tmp.boss == null)
            {
                tmp.boss = Instantiate(tmp.bossPrefab, tmp.bossSpawnlocalization);
                if (!tmp.boss.TryGetComponent<ObjectIdentifier>(out ObjectIdentifier OI))
                {
                    Debug.LogError("Boss doesn't hasve script ObjectIdentifier!");
                }
                OI.objectID = "Bs#" + spawnsBosses.IndexOf(tmp);
                OI.objectType = ObjectType.Boss;
            }
            else
            {
                tmp.boss.GetComponent<EnemyStats>().Restore();
                tmp.boss.SetActive(true);

                tmp.boss.transform.SetPositionAndRotation(tmp.bossSpawnlocalization.transform.position, tmp.bossSpawnlocalization.rotation);
            }
        }
    }
    public void SetDefeated(GameObject mob)
    {
        ObjectType objectType = mob.GetComponent<ObjectIdentifier>().objectType;
        switch (objectType)
        {
            case ObjectType.Enemy:

                spawnsEnemies.Find(x => x.enemy == mob).isDefeated = true;

                break;
            case ObjectType.Boss:

                BossSpawnInfo bossInfo = spawnsBosses.FirstOrDefault(x => x.boss == mob);

                if (bossInfo == null)
                {
                    Debug.LogError("Boss not found.");
                    return;
                }

                List<BossSpawnInfo> tmp = spawnsBosses.FindAll(x => x.WoL.objectID == spawnsBosses.Find(x => x.boss == mob).WoL.objectID);

                if(tmp.Count == 0)
                {
                    Debug.LogError("Not found any boss. Couldn't set 'defeated' for boss.");
                    return;
                }

                Destroy(mob);

                if(tmp.FindAll(x => x.boss.GetComponent<EnemyStats>().Alive  ).Count >0)
                {
                    return;
                }

                foreach(BossSpawnInfo s in tmp)
                {
                    s.isDefeated = true;
                }

                gameControllerScript.GetGameObjectByID(tmp.First().WoL.objectID).SetActive(false);
                BossCount--;

                break;
            default:

                Debug.LogError($"Failed to set 'defeated' state for mob type: {objectType}. Mob type is unknown.");

                break;
        }
    }
    public Transform GetLocalization(GameObject mob)
    {
        ObjectType objectType = mob.GetComponent<ObjectIdentifier>().objectType;

        switch (objectType)
        {
            case ObjectType.Enemy:

                return spawnsEnemies.Find(x => x.enemy == mob).enemySpawnlocalization;

            case ObjectType.Boss:

                return spawnsBosses.Find(x => x.boss == mob).bossSpawnlocalization;
                
            default:
                Debug.LogError($"Failed to get localization for mob type: {objectType}. Mob type is unknown.");
                return mob.transform;
        }
    }
}
