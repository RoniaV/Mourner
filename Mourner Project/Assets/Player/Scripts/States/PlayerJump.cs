/// <summary>Jumps and handles the jump animation and sound.</summary>
public class PlayerJump : AirMovementState
{
    public PlayerJump(PlayerFSM owner, StateMachine<PlayerFSM> machine, JumpSettings settings)
        : base(owner, machine, settings) { }

    public override void Enter()
    {
        if (!owner.CharacterJump.Jump())
        {
            owner.ChangeState(PlayerStates.Idle);
            return;
        }

        base.Enter();

        owner.Animator.SetBool("Jump", true);
        owner.SoundManager.PlaySound(PlayerSounds.Jump);
    }

    public override void Exit()
    {
        base.Exit();
        owner.Animator.SetBool("Jump", false);
    }
}
