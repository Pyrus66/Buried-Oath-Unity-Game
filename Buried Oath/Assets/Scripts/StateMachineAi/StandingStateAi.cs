using System.Threading;
using UnityEngine;
using UnityEngine.TextCore.Text;
using UnityEngine.Windows;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class StandingStateAi : StateAi
{
    bool aggroOnTargetBefore;
    public StandingStateAi(Enemy _enemy, StateMachineAi _stateMachineAi) : base(_enemy, _stateMachineAi)
    {
        enemy = _enemy;
        stateMachineAi = _stateMachineAi;
    }
    public override void Enter()
    {
        enemy.ResetAllTriggers();
        if (enemy.HasTriggerParameter(enemy.animator, "move"))
        {
            enemy.animator.SetTrigger("move");
        }
    }
    public override void HandleInput()
    {
        base.HandleInput();
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();

        enemy.animator.SetFloat("speed", enemy.agent.velocity.magnitude / enemy.agent.speed);

        if (enemy.targetPlayerStats != null &&
            enemy.targetPlayerStats.Alive &&
            enemy.attacking.selectedAttack != null &&
            enemy.attacking.selectedAttack.coolDown < enemy.timePassed &&
            Vector3.Distance(enemy.target.transform.position, enemy.transform.position) <= enemy.attacking.selectedAttack.range)
        {
            stateMachineAi.ChangeStateAi(enemy.attacking);
        }

        if (enemy.attacking.selectedAttack != null && 
            enemy.enemyStats.AnimationValue == 0 &&
            enemy.timePassed > enemy.attacking.selectedAttack.coolDown + enemy.AttackCD&&
            enemy.movementSM.currentStateAi == enemy.standing)
        {
            enemy.attacking.selectedAttack.isAnimationFinished = true;
            enemy.attacking.selectedAttack = null;
        }
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();

        if (enemy.target != null &&
            enemy.targetPlayerStats != null &&
            enemy.targetPlayerStats.Alive)
        {
            aggroOnTargetBefore = enemy.AggroOnTarget;
            if (enemy.CanSeeTarget())
            {
                if(aggroOnTargetBefore != enemy.AggroOnTarget)
                {
                    if (enemy.AggroOnTarget &&
                        enemy.HasTriggerParameter(enemy.animator, "scream"))
                    {
                        enemy.movementSM.ChangeStateAi(enemy.screaming);
                        return;
                    }
                }
                if (enemy.attacking.selectedAttack == null)
                {
                    enemy.attacking.SelectAttack();
                }
                enemy.agent.SetDestination(enemy.target.transform.position);
                enemy.SmoothLookAtTarget();
            }
            else
            {
                if (Time.time - enemy.lastTimeSawTarget > enemy.waitingTimeToReturn)
                {
                    enemy.agent.SetDestination(enemy.startLocalization.position);
                }

            }
        }
        
    }

    public override void Exit()
    {
        base.Exit();
    }


}
