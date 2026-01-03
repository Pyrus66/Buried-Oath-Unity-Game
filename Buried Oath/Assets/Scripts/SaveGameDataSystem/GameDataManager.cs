using UnityEngine;

public class GameDataManager : MonoBehaviour
{
    public static GameDataManager Instance;

    public bool isDataLoaded = false;
    public GameData LoadedGameData; 

    private void Start()
    {
        LoadedGameData = null;
    }
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public void LoadGameState(GameData gameData)
    {
        LoadedGameData = gameData;
        isDataLoaded = true;
    }
}
