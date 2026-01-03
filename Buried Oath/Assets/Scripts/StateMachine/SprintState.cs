using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.TextCore.Text;
using static UnityEngine.RuleTile.TilingRuleOutput;
public class SprintState : State
{
    float gravityValue;
    Vector3 currentVelocity;

    bool sprint;
    float playerSpeed;
    Vector3 cVelocity;
    public SprintState(Character _character, StateMachine _stateMachine) : base(_character, _stateMachine)
    {
        character = _character;
        stateMachine = _stateMachine;

    }
    public override void Enter()
    {
        base.Enter();
        character.ResetAllTriggers();
        character.animator.SetFloat("speed",1f);
        character.playerStats.CanStaminaRegen = false;
        sprint = true;
        input = Vector2.zero;
        velocity = Vector3.zero;
        currentVelocity = Vector3.zero;
        gravityVelocity.y = 0;
        playerSpeed = character.sprintSpeed;
        gravityValue = character.gravityValue;
    }

    public override void HandleInput()
    {
        base.Enter();
        input = moveAction.ReadValue<Vector2>();
        velocity = new Vector3(input.x, 0, input.y);
        
        velocity = velocity.x * character.cameraTransform.right.normalized + velocity.z * character.cameraTransform.forward.normalized;
        velocity.y = 0f;
        if (!sprintAction.IsPressed() ||
            input.sqrMagnitude < 0.65f ||
            !character.playerStats.CanStaminaDrain(character.playerStats.SprintCost))
        {
            sprint = false;
        }
        else
        {
            sprint = true;
        }
    }
    public override void LogicUpdate()
    {	
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();

        if (sprint)
        {
            StartSprint();
            character.playerStats.StaminaDrain(character.playerStats.SprintCost);
        }
        else
        {
            EndSprint();
        }

        gravityVelocity.y += gravityValue * Time.fixedDeltaTime;

        character.IsGrounded();
        if (character.IsGrounded() && gravityVelocity.y < 0)
        {
            gravityVelocity.y = 0f;
        }

        currentVelocity = Vector3.SmoothDamp(currentVelocity, velocity, ref cVelocity, character.velocityDampTime);

        Vector3 movement = currentVelocity * playerSpeed * Time.fixedDeltaTime + gravityVelocity * Time.fixedDeltaTime;

        character.rb.MovePosition(character.rb.position + movement);

        if (velocity.sqrMagnitude > 0)
        {
            Vector3 flatVelocity = new(velocity.x, 0, velocity.z);
            if (flatVelocity.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(flatVelocity);
                character.transform.rotation = Quaternion.Slerp(character.transform.rotation,
                    targetRotation, character.rotationDampTime);
            }
        }
    }
    void StartSprint()
    {
        if (character.animator.GetFloat("speed") < 1.5f)
        {
            float newSpeed = character.animator.GetFloat("speed") + (1f * Time.fixedDeltaTime);
            character.animator.SetFloat("speed", newSpeed, character.speedDampTime, 0.1f);
        }
    }

    void EndSprint()
    {
        if (character.animator.GetFloat("speed") > 1f && input.sqrMagnitude > 0)
        {
            float newSpeed = character.animator.GetFloat("speed") - (1f * Time.fixedDeltaTime);
            character.animator.SetFloat("speed", newSpeed, character.speedDampTime, 0.1f);
        }
        else
        {
            character.playerStats.CanStaminaRegen = true;
            stateMachine.ChangeState(character.standing);
        }
    }

}
