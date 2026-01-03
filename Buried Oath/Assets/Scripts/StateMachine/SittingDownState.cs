using UnityEngine;

public class SittingDownState : State
{
    readonly string nameState = "SitDown";

    float timer = 0;

    public SittingDownState(Character _character, StateMachine _stateMachine) : base(_character, _stateMachine)
    {
        character = _character;
        stateMachine = _stateMachine;
    }
    public override void Enter()
    {
        base.Enter();
        character.ResetAllTriggers();
        character.animator.SetFloat("speed", 0f);
        character.animator.SetTrigger("sitDown");
    }
    public override void LogicUpdate()
    {
        base.LogicUpdate();
        if(character.animator.GetCurrentAnimatorStateInfo(0).IsName(nameState))
        {
            timer = character.animator.GetCurrentAnimatorStateInfo(0).normalizedTime;
            if (timer >= 1)
            {
                if (character.gameControllerScript == null)
                {
                    return;
                }

                character.gameControllerScript.enemySpawner.SpawnEnemy();
                
                character.playerStats.Restore();
                character.equipment.RestorConsumableItem();
                character.gameControllerScript.SaveGameData();
                character.movementSM.ChangeState(character.standingUp);
            }
        }  
    }

    public override void Exit()
    {
        base.Exit();
    }

}
