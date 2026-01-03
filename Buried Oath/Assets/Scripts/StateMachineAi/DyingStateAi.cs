using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.TextCore.Text;

public class DyingStateAi : StateAi
{
    readonly string nameState = "Die";

    float timer = 0;

    public DyingStateAi(Enemy _enemy, StateMachineAi _stateMachineAi) : base(_enemy, _stateMachineAi)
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
        enemy.animator.SetTrigger("die");        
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
                enemy.gameObject.SetActive(false);
                enemy.gameControllerScript.enemySpawner.SetDefeated(enemy.gameObject);
            }
        }
    }
    public override void Exit()
    {
        base.Exit();
    }
}
