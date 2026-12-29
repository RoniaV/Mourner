using UnityEngine;

/// <summary>Momentum decay, aiming and landing shared by the jump and fall states.</summary>
public abstract class AirMovementState : State<PlayerFSM>
{
    private readonly AirMovementSettings movSettings;

    private Vector3 movDirection;
    private Vector3 smoothDirVelocity;


    protected AirMovementState(PlayerFSM owner, StateMachine<PlayerFSM> machine, AirMovementSettings movSettings)
        : base(owner, machine)
    {
        this.movSettings = movSettings;
    }

    public override void Enter()
    {
        owner.Gravitable.OnLanded += CharacterLanded;

        movDirection = owner.Movement.ActualVelocity.normalized;
        smoothDirVelocity = Vector3.zero;
        owner.SoundManager.StopFootstepSound();
    }

    public override void Exit()
    {
        owner.Gravitable.OnLanded -= CharacterLanded;
    }

    public override void Update()
    {
        // No air control: the character keeps the takeoff direction and slows down
        movDirection = Vector3.SmoothDamp(movDirection, Vector3.zero, ref smoothDirVelocity, movSettings.Inertia);
        owner.Movement.SetMovementDirection(movDirection);

        owner.UpdateAim();
    }

    private void CharacterLanded()
    {
        owner.SoundManager.PlaySound(PlayerSounds.Land);
        owner.Animator.SetBool("Fall", false);
        owner.ChangeState(PlayerStates.Idle);
    }
}
