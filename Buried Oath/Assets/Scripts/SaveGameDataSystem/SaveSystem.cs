using System.IO;
using UnityEngine;

public class SaveSystem : MonoBehaviour
{
    public static SaveSystem Instance;

    private string settingsPath;
    private string saveFilePath;
    private string scoreFilePath;
    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        Debug.Log("SaveSystem: Inicjalizacja...");
        saveFilePath = Application.persistentDataPath + "/gameData.json";
        scoreFilePath = Application.persistentDataPath + "/scoreData.json";
        settingsPath = Application.persistentDataPath + "/settingsData.json";
        LoadSettings();
    }
    public void SaveGame(GameData gameData)
    {
        string json = JsonUtility.ToJson(gameData, true); 
        File.WriteAllText(saveFilePath, json);    
        Debug.Log("Stan gry zapisany w: " + saveFilePath);
    }
    public GameData LoadGame()
    {
        if (File.Exists(saveFilePath))
        {
            string json = File.ReadAllText(saveFilePath);  
            GameData gameData = JsonUtility.FromJson<GameData>(json); 
            Debug.Log("Stan gry za³adowany!");
            return gameData;
        }
        else
        {
            Debug.LogWarning("Brak zapisanego stanu gry!");
            return null;
        }
    }
    public void DeleteSave()
    {
        if (File.Exists(saveFilePath))
        {
            File.Delete(saveFilePath);
            Debug.Log("Zapis gry zosta³ usuniêty.");
        }
        else
        {
            Debug.LogWarning("Brak pliku zapisu do usuniêcia.");
        }
    }
    public void SaveSettings(SettingsData settingsData)
    {
        string json = JsonUtility.ToJson(settingsData, true); 
        File.WriteAllText(settingsPath, json);          
        Debug.Log("Ustawienia zapisane w : " + settingsPath);
    }
    public SettingsData LoadSettings()
    {
        if (File.Exists(settingsPath))
        {
            string json = File.ReadAllText(settingsPath);    
            SettingsData settingsData = JsonUtility.FromJson<SettingsData>(json); 
            Debug.Log("Ustawienia za³adowane");
            return settingsData;
        }
        else
        {
            SettingsData settingsData = new SettingsData();
            SaveSettings(settingsData);
            Debug.LogWarning("Brak ustawien. Ustawiono domyslne");
            return settingsData;
        }
    }
    public void SaveScore(ScoreData scoreData)
    {
        string json = JsonUtility.ToJson(scoreData, true); 
        File.WriteAllText(scoreFilePath, json);            
        Debug.Log("Wynik gracza zosta³ zapisany: " + scoreFilePath);
    }
    public ScoreData LoadScore()
    {
        if (File.Exists(scoreFilePath))
        {
            string json = File.ReadAllText(scoreFilePath); 
            ScoreData scoreData = JsonUtility.FromJson<ScoreData>(json); 
            Debug.Log("Statystyki gracza zosta³y wczytane");
            return scoreData;
        }
        else
        {
            Debug.LogWarning("Brak statystyk gracza");
            return null;
        }
    }
    public void DeleteScore()
    {
        if (File.Exists(scoreFilePath))
        {
            File.Delete(scoreFilePath);
            Debug.Log("Statystyki gracza zostaly usuniete");
        }
        else
        {
            Debug.LogWarning("Brak statystyk gracza");
        }
    }

}
