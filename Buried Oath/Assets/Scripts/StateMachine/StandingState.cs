using UnityEngine;

public class StandingState : State
{
    float gravityValue;
    Vector3 currentVelocity;
    bool sprint;
    bool roll;
    bool useItem;
    float playerSpeed;
    bool attack;    
    Vector3 cVelocity;

    public StandingState(Character _character, StateMachine _stateMachine) : base(_character, _stateMachine)
    {
        character = _character;
        stateMachine = _stateMachine;
    }

    public override void Enter()
    {
        base.Enter();
        character.ResetAllTriggers();
        character.animator.SetTrigger("move");
        character.playerStats.CanStaminaRegen = true;
        sprint = false;
        roll = false;
        useItem = false;
        attack = false;
        input = Vector2.zero;
        currentVelocity = Vector3.zero;
        gravityVelocity.y = 0;
        velocity = character.playerVelocity;
        playerSpeed = character.playerSpeed;
        gravityValue = character.gravityValue;

    }
    public override void HandleInput()
    {
        base.HandleInput();

        if (sprintAction.triggered &&
            (character.animator.GetFloat("speed") > 0.8f))
        {
            sprint = true;
        }

        if (attackAction.triggered &&
            character.playerStats.CanStaminaDrain(character.equipment.RightHand.GetComponent<Weapon>().WeaponAttackCost))
        {
            attack = true;
        }

        if (rollAction.triggered &&
            moveAction.ReadValue<Vector2>() != new Vector2(0, 0) &&
            character.playerStats.CanStaminaDrain(character.playerStats.RollCost))
        {
            roll = true;
        }
        if(useItemAction.triggered)
        {
            if(character.equipment.countPotions > 0)
            {
                useItem = true;
            }
        }
        input = moveAction.ReadValue<Vector2>();
        velocity = new Vector3(input.x, 0, input.y);
        velocity = velocity.x * character.cameraTransform.right.normalized + velocity.z * character.cameraTransform.forward.normalized;
        velocity.y = 0f;
    }
    public override void LogicUpdate()
    {
        base.LogicUpdate();

        character.animator.SetFloat("speed", input.magnitude, character.speedDampTime, Time.deltaTime);

        if (sprint)
        {
            stateMachine.ChangeState(character.sprinting);
        }

        if (roll)
        {
            stateMachine.ChangeState(character.rolling);
        }

        if (attack)
        {
            stateMachine.ChangeState(character.attacking);
        }

        if(useItem)
        {
            stateMachine.ChangeState(character.usingItem);
        }

    }
    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();

        gravityVelocity.y += gravityValue * Time.fixedDeltaTime;
        if (character.IsGrounded() && gravityVelocity.y < 0)
        {
            gravityVelocity.y = 0f;
        }
        currentVelocity = Vector3.SmoothDamp(currentVelocity, velocity, ref cVelocity, character.velocityDampTime);
        Vector3 movement = (playerSpeed * currentVelocity + gravityVelocity) * Time.fixedDeltaTime;
        character.rb.MovePosition(character.rb.position + movement);
        if (velocity.sqrMagnitude > 0.001f)
        {
            Vector3 flatVelocity = new(velocity.x, 0, velocity.z);
            if (flatVelocity.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(flatVelocity);
                character.transform.rotation = Quaternion.Slerp(character.transform.rotation, targetRotation, character.rotationDampTime);
            }
        }
    }
    public override void Exit()
    {
        base.Exit();

        gravityVelocity.y = 0f;
        character.playerVelocity = new Vector3(input.x, 0, input.y);

        if (velocity.sqrMagnitude > 0)
        {
            character.transform.rotation = Quaternion.LookRotation(velocity);
        }

    }

}
