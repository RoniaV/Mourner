/// <summary>Stays crouched without moving.</summary>
public class CrouchIdle : GroundedState
{
    public CrouchIdle(PlayerFSM owner, StateMachine<PlayerFSM> machine) : base(owner, machine) { }

    public override void Enter()
    {
        // The character is already crouched when coming from CrouchWalk
        if (!owner.CharacterCrouch.Crouched && !owner.CharacterCrouch.ChangeCrouchState())
        {
            owner.ChangeState(PlayerStates.Idle);
            return;
        }

        owner.Animator.SetBool("Crouch", true);
        StandStill();
    }

    public override void Update()
    {
        owner.UpdateAim();

        if (!TryStandUp() && HasMoveInput)
            owner.ChangeState(PlayerStates.CrouchWalk);
    }
}
