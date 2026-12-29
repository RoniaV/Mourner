/// <summary>Air movement with the fall animation.</summary>
public class PlayerFall : AirMovementState
{
    public PlayerFall(PlayerFSM owner, StateMachine<PlayerFSM> machine, FallSettings settings)
        : base(owner, machine, settings) { }

    public override void Enter()
    {
        base.Enter();
        owner.Animator.SetBool("Fall", true);
    }
}
