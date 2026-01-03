using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour
{
    [SerializeField] Toggle showFpsCounter;
    MainMenu mainMenu;
    SaveSystem saveSystem;

    SettingsData settings;

    void Start()
    {
        mainMenu = MainMenu.Instance;
        saveSystem = SaveSystem.Instance;
        settings = saveSystem.LoadSettings();
        if(settings != null)
        {
            showFpsCounter.SetIsOnWithoutNotify(settings.showFPSCounter);
        }
        else
        {
            settings = new SettingsData();
        }
        if(saveSystem.LoadScore() != null)
        {
            GameObject.Find("/UI/SettingsLayout/DelScoreButton").GetComponent<Button>().interactable = true;
        }
        if (saveSystem.LoadGame() != null)
        {
            GameObject.Find("/UI/SettingsLayout/DelSaveButton").GetComponent<Button>().interactable = true;
        }
    }

    public void ShowFpsCounter()
    {
        settings.showFPSCounter = showFpsCounter.isOn;
        saveSystem.SaveSettings(settings);
    }
    public void DelSaveButton()
    {
        saveSystem.DeleteSave();
        mainMenu.GameData = null;
        GameObject.Find("/UI/SettingsLayout/DelSaveButton").GetComponent<Button>().interactable = false;
    }
    public void DelScore()
    {
        saveSystem.DeleteScore();
        GameObject.Find("/UI/SettingsLayout/DelScoreButton").GetComponent<Button>().interactable = false;
    }
}
