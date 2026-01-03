using UnityEngine;

public class GetDamageState : State
{
    readonly string nameState = "GetHit";
    public GetDamageState(Character _character, StateMachine _stateMachine) : base(_character, _stateMachine)
    {
        character = _character;
        stateMachine = _stateMachine;
    }
    public override void Enter()
    {
        base.Enter();
        character.ResetAllTriggers();
        character.animator.SetTrigger("getHit");
        character.equipment.SwitchAttack(0);
        if(character.attacking.selectedAttack!=null)
        {
            character.attacking.selectedAttack.isAnimationFinished = true;
        }
    }

    public override void HandleInput()
    {
        base.HandleInput();

    }
    public override void LogicUpdate()
    {
        if (character.animator.GetCurrentAnimatorStateInfo(0).IsName(nameState))
        {
            if (character.playerStats.GetDamageVar == 1)
            {
                character.movementSM.ChangeState(character.standing);
            }
        }

    }
    public override void Exit()
    {
        base.Exit();

    }
}
