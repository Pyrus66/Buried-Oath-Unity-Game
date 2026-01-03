using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.TextCore.Text;

public class StandingUpState : State
{
    readonly string nameState = "StandUp";

    float timer = 0;
    public StandingUpState(Character _character, StateMachine _stateMachine) : base(_character, _stateMachine)
    {
        character = _character;
        stateMachine = _stateMachine;
    }
    public override void Enter()
    {
        base.Enter();

        character.ResetAllTriggers();
        character.animator.SetFloat("speed", 0f);
        character.animator.SetTrigger("standUp");

    }
    public override void LogicUpdate()
    {
        base.LogicUpdate();
        if (character.animator.GetCurrentAnimatorStateInfo(0).IsName(nameState))
        {
            timer = character.animator.GetCurrentAnimatorStateInfo(0).normalizedTime;
            if (timer >= 1)
            {
                character.movementSM.ChangeState(character.standing);
            }
        }
        
    }
    public override void PhysicsUpdate()
    {

    }
    public override void Exit()
    {
        base.Exit();
        character.ResetAllTriggers();
    }
}
