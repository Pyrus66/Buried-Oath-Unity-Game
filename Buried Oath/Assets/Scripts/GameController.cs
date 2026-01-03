using System.Collections.Generic;
using UnityEngine;
using System.Reflection;
using Unity.VisualScripting;
using System.Collections;
using TMPro;
using UnityEngine.InputSystem.OnScreen;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class GameController : MonoBehaviour
{
    
    [SerializeField] Animator screenCanvasAnimator;
    public GameObject interactableButton;
    public EnemySpawner enemySpawner;
    public GameObject player;

    public int playerDeathsCount = 0;

    [SerializeField]float gameTime = 0;
    public float GameTime
    {
        get
        {  
            return gameTime;
        }
        set
        {
            gameTime = Mathf.Clamp(value, 0, 359999);
        }
    }


    public SaveSystem saveSystem;

    public static GameController Instance;
    public int objectCount;
    private Dictionary<string, ObjectIdentifier> objectDictionary = new();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        if(interactableButton == null)
        {
            Debug.LogError("Not set interactable button! Set the button in GameController");
            return;
        }
        if (enemySpawner == null)
        {
            Debug.LogError("Not set enemySpawner! Set the button in GameController");
            return;
        }
        if( player == null)
        {
            player = GameObject.FindWithTag("Player");
            
        }
        enemySpawner.SpawnEnemy();

        StartCoroutine(LoadGameState());        
    }
    private void FixedUpdate()
    {
        GameTime += Time.fixedDeltaTime;
    }
    public void RegisterObject(ObjectIdentifier obj)
    {
        if (!objectDictionary.ContainsKey(obj.objectID))
        {
            objectDictionary.Add(obj.objectID, obj);
        }
        else
        {
            Debug.LogError($"An object with ID {obj.objectID} already exists!");
        }
    }

    public ObjectIdentifier GetObjectByID(string id)
    {
        return objectDictionary.TryGetValue(id, out ObjectIdentifier obj) ? obj : null;
    }
    public GameObject GetGameObjectByID(string id)
    {
        ObjectIdentifier foundObject = GetObjectByID(id);
        return foundObject != null ? foundObject.gameObject : null;
    }
    public string GetIDByGameObject(GameObject obj)
    {
        if (obj.TryGetComponent<ObjectIdentifier>(out ObjectIdentifier identifier))
        {
            return identifier.objectID;
        }
        return null;
    }

    public ObjectType GetObjectTypeByID(string id)
    {
        return objectDictionary.TryGetValue(id, out ObjectIdentifier obj) ? obj.objectType : ObjectType.Unknown;
    }
    public void GameOver()
    {
        StartCoroutine(GameOverRoutine());
    }
    public void ReturnView()
    {
        StartCoroutine(ReturnViewCoroutine());
    }

    private IEnumerator GameOverRoutine()
    {
        screenCanvasAnimator.SetTrigger("death");
        playerDeathsCount++;
        Debug.Log("Death count: " + playerDeathsCount);

        Character character = player.GetComponent<Character>();

        while (!screenCanvasAnimator.GetCurrentAnimatorStateInfo(0).IsName("DeathScreen"))
        {
            yield return null;
        }

        while (screenCanvasAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1)
        {
            yield return null;
        }

        Debug.Log("Animacja œmierci siê rozpoczê³a.");

        player.transform.SetPositionAndRotation(
            character.LastBonfire.transform.Find("RespawnPoint").position,
            character.LastBonfire.transform.Find("RespawnPoint").rotation
        );

        Debug.Log("Animacja œmierci zakoñczona. Respawnowanie gracza...");

        enemySpawner.SpawnEnemy();
        player.GetComponent<PlayerStats>().Revive();
        
        player.SetActive(true);

        ReturnView();
        SaveGameData();
    }


    public void SaveGameData()
    {
        PlayerData playerDataTMP = new();

        playerDataTMP.transformData = new TransformData(player.transform);
        if(!player.TryGetComponent<PlayerStats>(out PlayerStats ps))
        {
            Debug.Log("Not found PlayerStats script. Cannot save!");
            return;
        }
        playerDataTMP.playerStatsData = new (ps);
        playerDataTMP.playerDeathsCount = playerDeathsCount;
        if (!player.TryGetComponent<Character>(out Character character))
        {
            Debug.Log("Not found Character script. Cannot save!");
            return;
        }
        if(character.LastBonfire != null)
        {
            playerDataTMP.idBonfire = character.LastBonfire.GetComponent<ObjectIdentifier>().objectID;
        }
        else
        {
            playerDataTMP.idBonfire = "Bf#0";
        }

        List<WallOfLightData> wallOfLightDatas = new();

        foreach (var pair in objectDictionary)
        {
            if (pair.Value.objectType == ObjectType.WallOfLight)
            {
                WallOfLightData tmp = new()
                {
                    wallID = pair.Key,
                    isActive = GetGameObjectByID(pair.Key).activeSelf,
                };
                wallOfLightDatas.Add(tmp);
            }
        }


        GameData gameData = new()
        {
            gameTime = GameTime,
            playerData = playerDataTMP,
            wallsOfLight = wallOfLightDatas
        };

        saveSystem.SaveGame(gameData);
    }

    public IEnumerator LoadGameState()
    {
        while(objectCount != objectDictionary.Count)
        {
            yield return null;
        }

        GameObject gameDataManager = GameObject.Find("GameDataManager");

        if (gameDataManager != null &&
            gameDataManager.TryGetComponent<GameDataManager>(out GameDataManager gameDataManagerScript) &&
            gameDataManagerScript.isDataLoaded)
        {
            InitializeGame(gameDataManagerScript.LoadedGameData);
        }
        else
        {
            player.GetComponent<Character>().LastBonfire = GetGameObjectByID("Bf#0");
            Debug.LogWarning("Nie znaleziono stanu gry! Rozpoczynamy now¹ grê.");
        }

        LoadSettings();

        ReturnView();

    }
    private void InitializeGame(GameData gameData)
    {
        player.transform.position = new Vector3(
            gameData.playerData.transformData.posX,
            gameData.playerData.transformData.posY,
            gameData.playerData.transformData.posZ);

        player.transform.rotation = new Quaternion(
            gameData.playerData.transformData.rotX,
            gameData.playerData.transformData.rotY,
            gameData.playerData.transformData.rotZ,
            gameData.playerData.transformData.rotW);

        player.transform.localScale = new Vector3(
            gameData.playerData.transformData.scaleX,
            gameData.playerData.transformData.scaleY,
            gameData.playerData.transformData.scaleZ);

        playerDeathsCount = gameData.playerData.playerDeathsCount;

        if (player.TryGetComponent<PlayerStats>(out PlayerStats ps))
        {
            ps.MaxHealthPoints = gameData.playerData.playerStatsData.maxHealthPoints;
            ps.HealthPoints = gameData.playerData.playerStatsData.healthPoints;
            ps.MaxStaminaPoints = gameData.playerData.playerStatsData.maxStaminaPoints;
            ps.StaminaPoints = gameData.playerData.playerStatsData.staminaPoints;
            ps.Souls = gameData.playerData.playerStatsData.souls;
            ps.Level = gameData.playerData.playerStatsData.souls;
        }
        if (player.TryGetComponent<Character>(out Character character))
        {
            character.LastBonfire = GetGameObjectByID(gameData.playerData.idBonfire);
        }

        GameTime = gameData.gameTime;

        Debug.Log($"Gracz umar³ {gameData.playerData.playerDeathsCount} razy.");
        int totalSeconds = Mathf.FloorToInt(GameTime);

        int hours = totalSeconds / 3600;
        int minutes = (totalSeconds % 3600) / 60;
        int seconds = totalSeconds % 60;
        string formattedTime = string.Format("{0:D2}:{1:D2}:{2:D2}", hours, minutes, seconds);

        Debug.Log($"Czas gry wynosi: {formattedTime}.");

        foreach(string a in objectDictionary.Keys)
        {
            if (objectDictionary[a].objectType == ObjectType.WallOfLight)
            {
                Debug.Log(a);

            }
        }
        foreach (WallOfLightData wol in gameData.wallsOfLight)
        {
            if (objectDictionary.ContainsKey(wol.wallID))
            {
                GetGameObjectByID(wol.wallID).SetActive(wol.isActive);
                Debug.Log($"Gra za³adowa³a WOl.{wol.wallID}");

            }
        }

        Debug.Log("Gra zosta³a za³adowana pomyœlnie.");
    }
    IEnumerator ReturnViewCoroutine()
    {
        screenCanvasAnimator.SetTrigger("returnView");
        while (!screenCanvasAnimator.GetCurrentAnimatorStateInfo(0).IsName("ReturnView"))
        {
            yield return null;
        }

        while (screenCanvasAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1)
        {
            yield return null;
        }

        screenCanvasAnimator.SetTrigger("default");
    }
    public void EndGame()
    {
        StartCoroutine(EndGameCoroutine());
        
    }
    IEnumerator EndGameCoroutine()
    {
        Debug.Log("End Game");
        GameObject EndGameScreen = GameObject.Find("UI/ScreenCanvas/EndGameScreen");
        EndGameScreen.SetActive(true);
        EndGameScreen.GetComponent<Button>().enabled = false;
        GameObject.Find("UI/ScreenCanvas/Layout").SetActive(false);
        player.SetActive(false);
        TextMeshProUGUI timmeString = GameObject.Find("UI/ScreenCanvas/EndGameScreen/TimeString").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI deathString = GameObject.Find("UI/ScreenCanvas/EndGameScreen/DeathString").GetComponent<TextMeshProUGUI>();
        int totalSeconds = Mathf.FloorToInt(GameTime);

        int hours = totalSeconds / 3600;
        int minutes = (totalSeconds % 3600) / 60;
        int seconds = totalSeconds % 60;
        string formattedTime = string.Format("{0:D2}:{1:D2}:{2:D2}", hours, minutes, seconds);

        timmeString.text = $"{formattedTime}";
        deathString.text = $"{playerDeathsCount} œmierci";

        ScoreData scoreData = new(totalSeconds, playerDeathsCount);
        saveSystem.SaveScore(scoreData);
        saveSystem.DeleteSave();
        float elapsedTime = 0f;
        while (elapsedTime < 5f)
        {
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        EndGameScreen.GetComponent<Button>().enabled = true;
    }
    public void BackToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
    void LoadSettings()
    {
        SettingsData settingsData = saveSystem.LoadSettings();

        if(settingsData.showFPSCounter)
        {
            GameObject.Find("UI/ScreenCanvas/Layout/FpsCounter").SetActive(true);
        }
    }
}
