using System.Collections;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "JumpAttack", menuName = "Attacks/JumpAttack")]
public class JumpAttack : AttackSO
{
    public float jumpHeight = 10f;
    public float attackSpeed = 1f;
    public override bool Execute(Enemy enemy, Transform target)
    {
        if (!base.Execute(enemy, target))
        {
            return false;
        }

        enemy.animator.applyRootMotion = false;
        enemy.enemyStats.AnimationValue = 0;
        enemy.StartCoroutine(Attack(enemy, target));

        return true;
    }
    protected override IEnumerator Attack(Enemy enemy, Transform target)
    {
        Vector3 startPos;
        Vector3 endPos;
        Vector3 middlePos;
        Vector3 peakPos;
        float elapsedTime = 0f;
        float duration;

        float speed = attackSpeed;
        AnimationClip clip = attackClips.First();

        enemy.animator.SetTrigger(animationTrigger);

        enemy.equipment.SwitchAttack(0);

        while (enemy.enemyStats.AnimationValue == 0)
        {
            yield return null;
        }

        startPos = enemy.transform.position;
        endPos = target.position;
        middlePos = Vector3.Lerp(startPos, endPos, 0.5f);
        peakPos = middlePos + Vector3.up * jumpHeight;

        duration = (clip.events[enemy.enemyStats.AnimationValue + 1].time - clip.events[enemy.enemyStats.AnimationValue].time) / speed;

        while (enemy.enemyStats.AnimationValue == 1)
        {
            enemy.transform.position = Vector3.Lerp(startPos, peakPos, elapsedTime / duration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        elapsedTime = 0f;
        duration = clip.events[enemy.enemyStats.AnimationValue + 1].time - clip.events[enemy.enemyStats.AnimationValue].time;

        enemy.equipment.SwitchAttack(1);

        while (enemy.enemyStats.AnimationValue == 2)
        {
            enemy.transform.position = Vector3.Lerp(peakPos, endPos, elapsedTime / duration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        while (enemy.enemyStats.AnimationValue == 3)
        {
            yield return null;
        }

        enemy.equipment.SwitchAttack(2);
        enemy.equipment.SwitchAttack(3);

        enemy.animator.applyRootMotion = true;
        isAnimationFinished = true;
    }
    protected override IEnumerator Attack(Character character, Transform target)
    {
        yield break;
    }
}
