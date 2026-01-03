using Unity.VisualScripting;
using UnityEngine;

public class DyingState : State
{
    readonly string nameState = "Die";

    float timer = 0;

    public DyingState(Character _character, StateMachine _stateMachine) : base(_character, _stateMachine)
    {
        character = _character;
        stateMachine = _stateMachine;
    }

    public override void Enter()
    {
        base.Enter();
        character.gameControllerScript.SaveGameData();
        character.ResetAllTriggers();
        character.equipment.SwitchAttack(0);
        if (character.attacking.selectedAttack != null)
        {
            character.attacking.selectedAttack.isAnimationFinished = true;
        }
        character.animator.SetTrigger("die");
        character.gameControllerScript.GameOver();
    }

    public override void HandleInput()
    {
        base.HandleInput();

    }
    public override void LogicUpdate()
    {
        if (character.animator.GetCurrentAnimatorStateInfo(0).IsName(nameState))
        {
            timer = character.animator.GetCurrentAnimatorStateInfo(0).normalizedTime;
            if (timer >= 1)
            {
                character.gameObject.SetActive(false);
            }
        }
    }
    public override void Exit()
    {
        base.Exit();
        character.ResetAllTriggers();
    }

}
