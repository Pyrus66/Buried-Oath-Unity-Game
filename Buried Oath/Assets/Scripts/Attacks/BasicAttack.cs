using System.Collections;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "BasicAttack", menuName = "Attacks/BasicAttack")]
public class BasicAttack : AttackSO
{

    public override bool Execute(Enemy enemy, Transform target)
    {
        if (!base.Execute(enemy, target))
        {
            return false;
        }
        if (attackClips == null || attackClips.Length == 0)
        {
            Debug.LogError("Nie ustawiono klipów animacji ataku!");
            return false;
        }
        enemy.animator.applyRootMotion = false;
        enemy.enemyStats.AnimationValue = 0;
        enemy.StartCoroutine(Attack(enemy, target));

        return true;
    }
    public override bool Execute(Character character, Transform target)
    {
        if (!base.Execute(character, target))
        {
            return false;
        }
        if (attackClips == null || attackClips.Length == 0)
        {
            Debug.LogError("Nie ustawiono klipów animacji ataku!");
            return false;
        }
        character.animator.applyRootMotion = false;
        character.playerStats.AnimationValue = 0;
        character.StartCoroutine(Attack(character, target));

        return true;
    }
    protected override IEnumerator Attack(Enemy enemy, Transform target)
    {
        int count = attackClips.Count();
        int i = 0;

        while (i < count)
        {
            enemy.animator.SetTrigger(animationTrigger);
            enemy.equipment.SwitchAttack(0);

            while (!enemy.animator.GetCurrentAnimatorStateInfo(0).IsName(animationStateName + i))
            {
                yield return null;
            }
            while (enemy.enemyStats.AnimationValue == 0)
            {
                yield return null;
            }
            enemy.equipment.SwitchAttack(1);

            while (enemy.enemyStats.AnimationValue == 1)
            {
                yield return null;
            }
            enemy.equipment.SwitchAttack(2);

            while (enemy.enemyStats.AnimationValue == 2)
            {
                yield return null;
            }
            if (Vector3.Distance(enemy.target.transform.position, enemy.transform.position) < range)
            {
                i++;
                continue;
            }

            enemy.equipment.SwitchAttack(3);
            break;
        }
        while (enemy.animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1)
        {
            yield return null;
        }

        isAnimationFinished = true;
        enemy.equipment.SwitchAttack(0);
    }

    protected override IEnumerator Attack(Character character, Transform target)
    {
        int count = attackClips.Count();
        int i = 0;
        bool attack = true;

        while (attack &&
            character.playerStats.CanStaminaDrain(character.equipment.RightHand.GetComponent<Weapon>().WeaponAttackCost))
        {
            attack = false;
            character.animator.SetTrigger(animationTrigger);
            character.equipment.SwitchAttack(0);
            character.playerStats.StaminaDrain(character.equipment.RightHand.GetComponent<Weapon>().WeaponAttackCost);

            if (character.transform.TryGetComponent<CameraLockOn>(out CameraLockOn clo))
            {
                if (clo.lockedTarget != null)
                {
                    Vector3 direction = (clo.lockedTarget.position - character.transform.position).normalized;
                    direction.y = 0;
                    character.transform.rotation = Quaternion.LookRotation(direction);
                }
            }

            AnimationClip clip = attackClips[i % attackClips.Length];

            while (!character.animator.GetCurrentAnimatorStateInfo(0)
                       .IsName(animationStateName + (i % count)))
            {
                yield return null;
            }

            if (clip.events.Length < 2)
            {
                Debug.LogError("Wybrany klip animacji nie zawiera wystarczaj¹cej liczby eventów.");
                yield break;
            }

            while (character.playerStats.AnimationValue == 0)
            {
                yield return null;
            }
            character.equipment.SwitchAttack(1);

            while (character.playerStats.AnimationValue == 1)
            {
                yield return null;
            }
            character.equipment.SwitchAttack(2);

            while (character.playerStats.AnimationValue == 2)
            {
                yield return null;
            }

            if (character.attacking.attack)
            {
                character.attacking.attack = false;
                attack = true;
                i++;
                continue;
            }

            character.equipment.SwitchAttack(3);
            break;
        }

        while (character.animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1)
        {
            Vector2 moveInput = character.attacking.moveAction.ReadValue<Vector2>();
            if (moveInput.magnitude > 0.1f)
            {
                break;
            }
            yield return null;
        }

        isAnimationFinished = true;
        character.equipment.SwitchAttack(0);
    }

    
}
