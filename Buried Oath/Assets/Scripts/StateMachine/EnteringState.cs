using Unity.VisualScripting;
using UnityEngine;

public class EnteringState : State
{
    readonly string nameState = "Enter";

    public string idWall;

    float timer = 0;
    float gravityValue;
    public EnteringState(Character _character, StateMachine _stateMachine) : base(_character, _stateMachine)
    {
        character = _character;
        stateMachine = _stateMachine;
    }
    public override void Enter()
    {
        base.Enter();
        character.ResetAllTriggers();
        character.animator.SetFloat("speed", 0f);
        character.animator.SetTrigger("enter");
        character.animator.applyRootMotion = false;
        gravityValue = character.gravityValue;
    }

    public override void HandleInput()
    {
        base.HandleInput();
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
                //character.animator.SetTrigger("move");

            }
        }
    }
    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();

        Vector3 movement = 1.75f * Time.fixedDeltaTime * character.transform.forward + gravityVelocity * Time.fixedDeltaTime;

        character.rb.MovePosition(character.rb.position + movement);
    }
    public override void Exit()
    {
        base.Exit();
        Collider playerCollider = character.gameObject.GetComponent<Collider>();
        GameObject wall = character.gameControllerScript.GetGameObjectByID(idWall);
        if(!wall.GetComponent<InteractableWallOfLight>().IsEnterToBoss)
        {
            wall.SetActive(false);
        }
        Collider objectCollider = wall.GetComponent<Collider>();
        Physics.IgnoreCollision(playerCollider, objectCollider,false);
        character.ResetAllTriggers();
        character.animator.applyRootMotion = true;
    }
}
