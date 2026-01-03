using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class AttackState : State
{
    public bool attack;
    public bool move;

    public AttackSO selectedAttack;
    public AttackState(Character _character, StateMachine _stateMachine) : base(_character, _stateMachine)
    {
        character = _character;
        stateMachine = _stateMachine;
    }

    public override void Enter()
    {
        base.Enter();
        character.ResetAllTriggers();
        character.equipment.SwitchAttack(0);
        character.playerStats.CanStaminaRegen = false;
        character.animator.applyRootMotion = true;
        character.animator.SetFloat("speed", 0f);
        attack = false;
        move = false;
        SelectAttack();
        character.StartCoroutine(PerformAttack());
    }

    public override void HandleInput()
    {
        base.HandleInput();
        input = moveAction.ReadValue<Vector2>();
        if (attackAction.triggered && character.playerStats.CanStaminaDrain(character.equipment.RightHand.GetComponent<Weapon>().WeaponAttackCost))
        {
            attack = true;
        }
        if (moveAction.triggered || input.x != 0 || input.y != 0)
        {
            move = true;
        }
    }
    public override void LogicUpdate()
    {
        base.LogicUpdate();
    }
    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();

    }
    public override void Exit()
    {
        base.Exit();
        character.equipment.SwitchAttack(0);
        character.animator.applyRootMotion = false;
    }
    public void SelectAttack()
    {
        if (selectedAttack != null)
        {
            return;
        }
        if (character.attacks.Count <= 0)
        {
            return;
        }
        selectedAttack = character.attacks[0];
    }
    private IEnumerator PerformAttack()
    {
        if (selectedAttack.Execute(character, character.GetComponent<CameraLockOn>().lockedTarget))
        {
            while (!selectedAttack.isAnimationFinished)
            {
                yield return null;
            }
            character.attacking.selectedAttack = null;
        }
        else
        {
            Debug.LogWarning("Failed to execute PerformAttack. Missing animation or events!");
        }

        if (character.movementSM.currentState == character.attacking)
        {
            character.movementSM.ChangeState(character.standing);
        }
    }
}

