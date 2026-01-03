using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.TextCore.Text;

public class ScreamingStateAi : StateAi
{
    readonly string nameState = "Scream";
    float timer = 0;
    public ScreamingStateAi(Enemy _enemy, StateMachineAi _stateMachineAi) : base(_enemy, _stateMachineAi)
    {
        enemy = _enemy;
        stateMachineAi = _stateMachineAi;
    }
    public override void Enter()
    {
        base.Enter();
        enemy.ResetAllTriggers();
        enemy.animator.SetFloat("speed", 0f);
        enemy.animator.SetTrigger("scream");
    }
    public override void HandleInput()
    {
        base.HandleInput();

    }
    public override void LogicUpdate()
    {
        base.LogicUpdate();
        if (enemy.animator.GetCurrentAnimatorStateInfo(0).IsName(nameState))
        {
            timer = enemy.animator.GetCurrentAnimatorStateInfo(0).normalizedTime;
            if (timer >= 1)
            {
                enemy.movementSM.ChangeStateAi(enemy.standing);
            }
        }
    }
    public override void Exit()
    {
        base.Exit();
        enemy.ResetAllTriggers();
    }
}
