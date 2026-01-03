using System.Collections;
using UnityEngine;

public abstract class AttackSO : ScriptableObject
{
    public string attackName;
    public string animationTrigger;
    public string animationStateName;
    public AnimationClip[] attackClips;

    public float range;

    public bool leftHand;
    public bool RightHand;

    public float attackCost;
    public bool isAnimationFinished = false;

    public float coolDown;

    public virtual bool Execute(Enemy enemy, Transform target)
    {
        isAnimationFinished = false;
        if (enemy.animator == null)
        {
            Debug.LogError("Animator is not assigned!");
            return false;
        }

        return true;
    }

    public virtual bool Execute(Character character, Transform target)
    {
        isAnimationFinished = false;
        if (character.animator == null)
        {
            Debug.LogError("Animator is not assigned!");
            return false;
        }

        return true;
    }
    protected abstract IEnumerator Attack(Enemy enemy, Transform target);
    protected abstract IEnumerator Attack(Character character, Transform target);
}
