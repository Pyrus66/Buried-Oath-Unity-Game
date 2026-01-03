using UnityEngine;

public class Mob : MonoBehaviour
{
    public Animator animator;
    [HideInInspector]
    public Equipment equipment;
    GameObject gameController;
    public GameController gameControllerScript;
    protected virtual void Start()
    {
        animator = GetComponent<Animator>();
        equipment = GetComponent<Equipment>();
        gameController = GameObject.FindWithTag("GameController");
        if (gameController == null)
        {
            Debug.LogError("Not found GameController!");
        }
        if (!gameController.TryGetComponent<GameController>(out gameControllerScript))
        {
            Debug.LogError("Found GameController, but doesn't have GameControllerScript!");
        }
    }

    public virtual void ResetAllTriggers(Animator anim)
    {
        foreach (var param in anim.parameters)
        {
            if (param.type == AnimatorControllerParameterType.Trigger)
            {
                anim.ResetTrigger(param.name);
            }
        }
        anim.SetFloat("speed", 0f);
    }
    public virtual bool HasTriggerParameter(Animator anim, string triggerName)
    {
        if (anim == null)
        {
            Debug.LogWarning("Animator is null!");
            return false;
        }

        foreach (var parameter in anim.parameters)
        {
            if (parameter.type == AnimatorControllerParameterType.Trigger && parameter.name == triggerName)
            {
                return true;
            }
        }
        return false;
    }
}
