using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.TextCore.Text;
using static UnityEngine.RuleTile.TilingRuleOutput;
public class AttackStateAi : StateAi
{

    bool attack;
    bool move;

    int attackState;

    public  AttackSO selectedAttack;

    public AttackStateAi(Enemy _enemy, StateMachineAi _stateMachineAi) : base(_enemy, _stateMachineAi)
    {
        enemy = _enemy;
        stateMachineAi = _stateMachineAi;
    }

    public override void Enter()
    {
        base.Enter();
        enemy.ResetAllTriggers();
        enemy.agent.isStopped = true;
        enemy.equipment.SwitchAttack(0);
        SelectAttack();
        enemy.animator.applyRootMotion = true;
        enemy.animator.SetFloat("speed", 0f);
        attack = false;
        move = false;

        enemy.StartCoroutine(PerformAttack());
    }

    public override void HandleInput()
    {
        base.HandleInput();

        if (enemy.targetPlayerStats.Alive &&
            enemy.attacks.FindAll(x => x.range >= Vector3.Distance(enemy.target.transform.position, enemy.transform.position)).Count > 0 )
        {
            attack = true;
            enemy.timePassed = 0;
        }

        if (!enemy.targetPlayerStats.Alive || Vector3.Distance(enemy.target.transform.position, enemy.transform.position) > enemy.AttackRange )
        {
            move = true;
        }
        
    }
    public override void LogicUpdate()
    {
        base.LogicUpdate();

        if (enemy.enemyStats.AnimationValue < 1)
        {
            enemy.SmoothLookAtTarget();
        }
    }
    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();   
    }
    public override void Exit()
    {
        base.Exit();
        enemy.timePassed = 0;
        enemy.animator.applyRootMotion = false;
        enemy.agent.isStopped = false;
    }
    public void SelectAttack()
    {
        if(selectedAttack!=null)
        {
            return;
        }
        if (enemy.attacks.Count <= 0)
        {
            return;
        }
        //List<AttackSO> availableAttacks = enemy.attacks.FindAll(x => x.range > Vector3.Distance(enemy.target.transform.position, enemy.transform.position));
        List<AttackSO> availableAttacks = enemy.attacks
        .Where(x => x.range > Vector3.Distance(enemy.target.transform.position, enemy.transform.position) && x.coolDown < enemy.timePassed)
        .ToList();

        if (availableAttacks.Count == 0)
        {
            return;
        }

        float minRange = availableAttacks.Min(x => x.range);

        List<AttackSO> bestAttacks = availableAttacks.Where(x => x.range == minRange).ToList();

        // Losowy wybór spoœród najlepszych ataków
        selectedAttack = bestAttacks[Random.Range(0, bestAttacks.Count)];
        enemy.selectedAttack = selectedAttack;
        //selectedAttack = availableAttacks[Random.Range(0, availableAttacks.Count - 1)];
        //enemy.StartCoroutine(PerformAttack());
    }
    private IEnumerator PerformAttack()
    {
        //selectedAttack.Execute(enemy, enemy.target.transform);

        //if (selectedAttack.animationClips.Count > 0 && selectedAttack.animationClips.All(clip => clip != null)  && selectedAttack.animationClips.All(clip => clip.events.Length>0))
        //{
        //    while (enemy.enemyStats.AnimationValue != selectedAttack.animationClips.Last().events[^1].intParameter)
        //    {
        //        yield return null;
        //    }
        //    enemy.attacking.selectedAttack = null;
        //}

        if (selectedAttack.Execute(enemy, enemy.target.transform))
        {
            while (!selectedAttack.isAnimationFinished)
            {
                yield return null;
            }
            enemy.attacking.selectedAttack = null;
        }
        else
        {
            Debug.LogWarning("Failed to execute PerformAttack. Missing animation or events!");
        }


        if (enemy.movementSM.currentStateAi == enemy.attacking)
        {
            enemy.movementSM.ChangeStateAi(enemy.standing);
        }
    }
}

