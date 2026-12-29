/// <summary>Base class for the states of a StateMachine. Override only the hooks the state needs.</summary>
public abstract class State<TOwner>
{
    protected readonly TOwner owner;
    protected readonly StateMachine<TOwner> machine;


    protected State(TOwner owner, StateMachine<TOwner> machine)
    {
        this.owner = owner;
        this.machine = machine;
    }

    public virtual void Enter() { }

    public virtual void Update() { }

    public virtual void FixedUpdate() { }

    public virtual void Exit() { }
}
