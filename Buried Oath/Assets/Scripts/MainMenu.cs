using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    public static MainMenu Instance;
    [SerializeField] private string sceneName;
    public SaveSystem saveSystem;
    GameData gameData;
    SettingsData settingsData;
    string loadedScene = string.Empty;
    string LoadedScene
    {
        get
        {
            return loadedScene;
        }
        set
        {
            if (loadedScene != string.Empty)
            {
                SceneManager.UnloadSceneAsync(loadedScene);
            }
            else
            {

            }

            loadedScene = value;
        }
    }
    public GameData GameData
    {
        get
        {
            return gameData;
        }
        set
        {
            gameData = value;
            if(gameData == null)
            {
                GameObject.Find("/Canvas/Buttons/ContinueButton").GetComponent<Button>().interactable = (gameData != null);
            }
        }
    }
    [SerializeField] Sprite selectedSprit;
    [SerializeField] Sprite unselectedSprite;

    GameObject selectedButton;
    public GameObject SelectedButton
    {
        get
        {
            return selectedButton;
        }
        set
        {
            if (selectedButton != null)
            {
                selectedButton.GetComponent<Image>().sprite = unselectedSprite;
            }

            selectedButton = value;

            if (selectedButton != null)
            {
                selectedButton.GetComponent<Image>().sprite = selectedSprit;
            }
            else
            {
                selectedButton.GetComponent<Image>().sprite = unselectedSprite;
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
        LoadedScene = "GameLogo";

        SceneManager.LoadSceneAsync("GameLogo", LoadSceneMode.Additive);

        selectedButton = null;

        if (GameObject.Find("/Canvas/VersionText").TryGetComponent<TextMeshProUGUI>(out TextMeshProUGUI versionText))
        {
            versionText.text = "v" + Application.version;
        }
        GameData = saveSystem.LoadGame();

        if (GameData != null)
        {
            Debug.Log("Zapis znaleziony!");
        }
        else
        {
            Debug.LogWarning("Brak zapisu gry!");
        }
    }

    public void NewGame()
    {
        selectedButton = GameObject.Find("/Canvas/Buttons/NewGameButton");
        LoadNewScene(sceneName);
    }

    public void Continue()
    {
        if (GameData != null)
        {
            SelectedButton = GameObject.Find("/Canvas/Buttons/ContinueButton");
            LoadNewScene(sceneName);
            GameDataManager.Instance.LoadGameState(GameData);
        }
        else
        {
            Debug.LogWarning("Nie znaleziono zapisanego stanu gry!");
        }
    }
    public void Settings()
    {
        SelectedButton = GameObject.Find("/Canvas/Buttons/SettingsButton");
        if (SceneManager.GetSceneByName("Settings").isLoaded)
        {
            Debug.Log("Scena 'Settings' jest ju¿ za³adowana!");
            return;
        }
        LoadedScene = "Settings";

        SceneManager.LoadSceneAsync("Settings", LoadSceneMode.Additive);
    }
    public void Statistic()
    {
        SelectedButton = GameObject.Find("/Canvas/Buttons/StatisticsButton");
        if (SceneManager.GetSceneByName("Statistics").isLoaded)
        {
            Debug.Log("Scena 'Statistics' jest ju¿ za³adowana!");
            return;
        }
        LoadedScene = "Statistics";
        SceneManager.LoadSceneAsync("Statistics", LoadSceneMode.Additive);
    }
    public void QuitGame()
    {
        Application.Quit();
    }
    public void LoadNewScene(string sceneName)
    {
        PlayerPrefs.SetString("NextScene", sceneName);
        SceneManager.LoadScene("LoadingScreen");
    }

}
