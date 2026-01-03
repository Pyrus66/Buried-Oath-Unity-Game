using Unity.VisualScripting;
using UnityEngine;

public class UsingItemState : State
{
    readonly string nameState = "Drink";
    float timer = 0;
    public UsingItemState(Character _character, StateMachine _stateMachine) : base(_character, _stateMachine)
    {
        character = _character;
        stateMachine = _stateMachine;
    }
    public override void Enter()
    {
        base.Enter();

        character.ResetAllTriggers();
        character.equipment.countPotions -= 1;
        character.equipment.UsePotion();
        character.animator.SetTrigger("drink");
        character.playerStats.Heal(250f);
        GameObject.Find("UI/ScreenCanvas/Layout/UsePotions").GetComponent<UsePotion>().UpdateCount(character.equipment.countPotions);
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
        character.equipment.TakeOffWeapon();
        character.equipment.PutOnWeapon();
        character.ResetAllTriggers();
    }
}
