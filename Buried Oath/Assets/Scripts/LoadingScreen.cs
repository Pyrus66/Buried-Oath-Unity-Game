using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem;

public class LoadingScreen : MonoBehaviour
{
    public TextMeshProUGUI loadingText;

    private PlayerInput playerInput;
    private AsyncOperation operation;
    private bool canActivate = false;
    string screenText;

    void Start()
    {
        playerInput = GetComponent<PlayerInput>();
        playerInput.actions["AnyKey"].performed += OnAnyKeyPressed;
        StartCoroutine(LoadSceneAsync());
        screenText = "Wczytywanie zakoñczone.\nNaciœnij , aby kontynuowaæ!";
    }

    IEnumerator LoadSceneAsync()
    {
        string sceneToLoad = PlayerPrefs.GetString("NextScene", "MainScene");
        operation = SceneManager.LoadSceneAsync(sceneToLoad);
        operation.allowSceneActivation = false;

        while (!operation.isDone)
        {
            float progress = Mathf.Clamp01(operation.progress / 0.9f);
            loadingText.text = $"£adowanie: {progress * 100:F0}%";

            if (operation.progress >= 0.9f)
            {
                loadingText.text = screenText;
                canActivate = true;
            }
            yield return null;
        }
    }

    private void OnAnyKeyPressed(InputAction.CallbackContext context)
    {
        if (canActivate)
        {
            screenText = "Przenoszenie do gry";
            loadingText.text = screenText;
            operation.allowSceneActivation = true;
        }
    }

    private void OnDestroy()
    {
        playerInput.actions["AnyKey"].performed -= OnAnyKeyPressed;
    }
}
