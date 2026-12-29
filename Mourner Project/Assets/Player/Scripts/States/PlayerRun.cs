/// <summary>Running movement while the run input is held.</summary>
public class PlayerRun : GroundedState
{
    private readonly RunSettings settings;


    public PlayerRun(PlayerFSM owner, StateMachine<PlayerFSM> machine, RunSettings settings) : base(owner, machine)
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
        else if (!owner.Controls.Gameplay.Run.IsPressed())
            owner.ChangeState(PlayerStates.Walking);
        else if (!TryJump())
            TryBell();
    }
}
