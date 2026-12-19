/// <summary>
/// Defines the callbacks invoked by the owning state machine. States are plain C# objects and can request a transition through their owner.
/// </summary>
public abstract class State
{
    protected FSM fSM;

    public State(FSM fSM)
    { this.fSM = fSM; }

    public abstract void EnterState();
    public abstract void FixedUpdateState();
    public abstract void UpdateState();
    public abstract void ExitState();
}
