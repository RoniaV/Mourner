/// <summary>Stands still and waits for movement or action input.</summary>
public class PlayerIdle : GroundedState
{
    public PlayerIdle(PlayerFSM owner, StateMachine<PlayerFSM> machine) : base(owner, machine) { }

    public override void Enter()
    {
        StandStill();
    }

    public override void Update()
    {
        owner.UpdateAim();

        // The character can still be crouched after falling off a ledge
        if (owner.CharacterCrouch.Crouched)
            owner.ChangeState(PlayerStates.CrouchIdle);
        else if (HasMoveInput)
            owner.ChangeState(PlayerStates.Walking);
        else if (!TryJump() && !TryCrouch())
            TryBell();
    }
}
