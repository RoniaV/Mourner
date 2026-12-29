/// <summary>Crouched movement.</summary>
public class CrouchWalk : GroundedState
{
    private readonly CrouchWalkSettings settings;


    public CrouchWalk(PlayerFSM owner, StateMachine<PlayerFSM> machine, CrouchWalkSettings settings) : base(owner, machine)
    {
        this.settings = settings;
    }

    public override void Enter()
    {
        StartMoving(settings);
    }

    public override void Update()
    {
        Move(settings, settings.FootstepCadence);
        owner.UpdateAim();

        if (!TryStandUp() && !HasMoveInput)
            owner.ChangeState(PlayerStates.CrouchIdle);
    }
}
