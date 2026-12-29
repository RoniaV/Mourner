/// <summary>Walking movement, with transitions to running, jumping, crouching and the bell.</summary>
public class PlayerWalk : GroundedState
{
    private readonly WalkSettings settings;


    public PlayerWalk(PlayerFSM owner, StateMachine<PlayerFSM> machine, WalkSettings settings) : base(owner, machine)
    {
        this.settings = settings;
    }

    public override void Enter()
    {
        StartMoving(settings);
    }

    public override void Update()
    {
        Move(settings);
        owner.UpdateAim();

        if (!HasMoveInput)
            owner.ChangeState(PlayerStates.Idle);
        else if (owner.Controls.Gameplay.Run.IsPressed())
            owner.ChangeState(PlayerStates.Running);
        else if (!TryJump() && !TryCrouch())
            TryBell();
    }
}
