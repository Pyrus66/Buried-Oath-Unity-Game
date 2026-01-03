public class StateMachineAi
{
    public StateAi currentStateAi;

    public void Initialize(StateAi startingStateAi)
    {
        currentStateAi = startingStateAi;
        startingStateAi.Enter();
    }

    public void ChangeStateAi(StateAi newStateAi)
    {
        currentStateAi.Exit();

        currentStateAi = newStateAi;
        newStateAi.Enter();
    }


}
