using UnityEngine;

public class GetDamageStateAi : StateAi
{
    public GetDamageStateAi(Enemy _enemy, StateMachineAi _stateMachineAi) : base(_enemy, _stateMachineAi)
    {
        enemy = _enemy;
        stateMachineAi = _stateMachineAi;
    }
    public override void Enter()
    {
        base.Enter();
        enemy.ResetAllTriggers();
        enemy.equipment.SwitchAttack(0);
        if (enemy.attacking.selectedAttack != null)
        {
            enemy.attacking.selectedAttack.isAnimationFinished = true;
        }
        enemy.animator.SetTrigger("getHit");
    }
    public override void HandleInput()
    {
        base.HandleInput();

    }
    public override void LogicUpdate()
    {
        if(enemy.enemyStats.GetDamageVar == 1)
        {
            enemy.movementSM.ChangeStateAi(enemy.standing);
        }
    }
    public override void Exit()
    {
        base.Exit();

    }
}
