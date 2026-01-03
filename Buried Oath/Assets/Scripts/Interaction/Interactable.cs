using UnityEngine;
using UnityEngine.TextCore.Text;

public class Interactable : MonoBehaviour
{
    [Header("Interaction Data")]
    public string interactableObjectName = "";
    public float interactionDistance = 2;
    public bool isInteractable = true;
    public GameObject interactableButtom;
    public GameController gameController;

    public virtual void Start()
    {
        GameObject.FindGameObjectWithTag("GameController").TryGetComponent<GameController>(out GameController gc);
        gameController = gc;
        interactableButtom = gameController.interactableButton;
    }

    public virtual void TargetOn()
    {
        if (interactableButtom == null || !isInteractable)
        {
            interactableButtom.SetActive(false);
            return;
        }
        interactableButtom.SetActive(true);
    }

    public virtual void TargetOff()
    {
        if(interactableButtom == null)
            return;

        interactableButtom.SetActive(false);
    }

    public virtual void Interact(Character character = null)
    {
        if (isInteractable) Interaction();
    }

    protected virtual void Interaction()
    {
        print("interact with: " + this.name);
    }

    protected virtual void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, interactionDistance);
    }
    protected virtual void OnDestroy()
    {
        TargetOff();
    }
}
