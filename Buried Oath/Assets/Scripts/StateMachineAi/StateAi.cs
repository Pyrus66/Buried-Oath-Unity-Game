using UnityEngine;

public class StateAi
{
    public Enemy enemy;
    public StateMachineAi stateMachineAi;

    public StateAi(Enemy _enemy, StateMachineAi _stateMachineAi)
    {
        enemy = _enemy;
        stateMachineAi = _stateMachineAi;
    }
    public virtual void Enter()
    {
        //StateUI.instance.SetStateText(this.ToString());
        Debug.Log("Enter StateAi: " + this.ToString());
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
