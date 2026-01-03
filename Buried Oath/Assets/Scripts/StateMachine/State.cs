using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class State
{
    public Character character;
    
    public StateMachine stateMachine;

    protected Vector3 gravityVelocity;
    protected Vector3 velocity;
    protected Vector2 input;

    public InputAction moveAction;
    public InputAction rollAction;
    public InputAction sprintAction;
    public InputAction attackAction;
    public InputAction lockOnAction;
    public InputAction useItemAction;

    public State(Character _character, StateMachine _stateMachine)
	{
        character = _character;
        stateMachine = _stateMachine;

        moveAction = character.playerInput.actions["Move"];
        rollAction = character.playerInput.actions["Roll"];
        sprintAction = character.playerInput.actions["Sprint"];
        attackAction = character.playerInput.actions["Attack"];
        lockOnAction = character.playerInput.actions["LockOn"];
        useItemAction = character.playerInput.actions["UseItem"];

    }

    public virtual void Enter()
    {
		//Debug.Log("Enter State: "+this.ToString());
    }

    public virtual void HandleInput()
    {

    }

    public virtual void LogicUpdate()
    {

    }

    public virtual void PhysicsUpdate()
    {

    }

    public virtual void Exit()
    {

    }
}

