using System;

/// <summary>Minimal state machine. The owner calls Update/FixedUpdate and changes states with ChangeState.</summary>
public class StateMachine<TOwner>
{
    public event Action<State<TOwner>, State<TOwner>> StateChanged;

    public State<TOwner> CurrentState { get; private set; }
    public State<TOwner> PreviousState { get; private set; }


    public void ChangeState(State<TOwner> newState)
    {
        if (newState == CurrentState)
            return;

        CurrentState?.Exit();

        PreviousState = CurrentState;
        CurrentState = newState;

        CurrentState?.Enter();
        StateChanged?.Invoke(PreviousState, CurrentState);
    }

    public void Update()
    {
        CurrentState?.Update();
    }

    public void FixedUpdate()
    {
        CurrentState?.FixedUpdate();
    }
}
