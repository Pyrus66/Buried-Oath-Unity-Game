using Unity.VisualScripting;
using UnityEngine;

public class ObjectIdentifier : MonoBehaviour
{
    public string objectID;
    public ObjectType objectType;

    private void OnEnable()
    {
        GameObject gameController = GameObject.FindWithTag("GameController");
        if (gameController == null)
        {
            Debug.LogError("Not found GameController!");
        }
        if (!gameController.TryGetComponent<GameController>(out GameController gameControllerScript))
        {
            Debug.LogError("Found GameController, but doesn't have GameControllerScript!");
        }
        gameControllerScript.objectCount++;
    }
    private void Start()
    {
        GameController.Instance.RegisterObject(this);
    }

}
