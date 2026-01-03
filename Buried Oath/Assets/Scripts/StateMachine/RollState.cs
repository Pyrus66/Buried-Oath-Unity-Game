using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.TextCore.Text;

public class RollState : State
{
    float gravityValue;

    Vector3 currentVelocity;

    Vector3 cVelocity;

    bool move;
    bool roll;

    Vector2 inputUpdated;

    public RollState(Character _character, StateMachine _stateMachine) : base(_character, _stateMachine)
    {
        character = _character;
        stateMachine = _stateMachine;
    }

    public override void Enter()
    {
        base.Enter();
        character.ResetAllTriggers();
        character.playerStats.CanStaminaRegen = false;
        character.playerStats.StaminaDrain(character.playerStats.RollCost);


        character.playerStats.SwitchRoll(0);
        character.animator.SetTrigger("roll");

        move = false;

        input = moveAction.ReadValue<Vector2>();
        Vector2 normalizedInput = input.normalized;
        inputUpdated = normalizedInput;

        currentVelocity = Vector3.zero;

        gravityValue = character.gravityValue;

        velocity = new Vector3(normalizedInput.x, 0, normalizedInput.y);
        velocity = velocity.x * character.playerSpeed * character.cameraTransform.right.normalized + 
                   velocity.z * character.playerSpeed * character.cameraTransform.forward.normalized;
        velocity.y = 0f;
    }
    public override void HandleInput()
    {
        base.HandleInput();
        inputUpdated = moveAction.ReadValue<Vector2>();

        if (character.playerStats.Roll == 3 && moveAction.triggered)
        {
            move = true;
        }
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();
        character.animator.SetFloat("speed", inputUpdated.magnitude, character.speedDampTime, Time.deltaTime);

        if (character.playerStats.Roll == 4 || move)
        {
            //character.animator.SetTrigger("move");
            stateMachine.ChangeState(character.standing);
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

        currentVelocity = Vector3.SmoothDamp(currentVelocity, velocity, ref cVelocity, character.velocityDampTime * 0.5f);

        Vector3 movement = currentVelocity * Time.fixedDeltaTime + gravityVelocity * Time.fixedDeltaTime;

        character.rb.MovePosition(character.rb.position + movement);

        if (velocity.sqrMagnitude > 0)
        {
            Vector3 flatVelocity = new Vector3(velocity.x, 0, velocity.z);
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
        character.playerVelocity = new Vector3(0, 0, 0);

        if (velocity.sqrMagnitude > 0)
        {
            character.transform.rotation = Quaternion.LookRotation(velocity);
        }

        character.playerStats.CanStaminaRegen = true;
    }
}
