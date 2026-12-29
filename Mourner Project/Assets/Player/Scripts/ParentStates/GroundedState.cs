using UnityEngine;

/// <summary>Input checks, transitions and camera-relative movement shared by the states on the ground.</summary>
public abstract class GroundedState : State<PlayerFSM>
{
    private Vector2 smoothInputValue;
    private Vector2 smoothInputVelocity;

    protected Vector2 MoveInput => owner.Controls.Gameplay.Move.ReadValue<Vector2>();
    protected bool HasMoveInput => MoveInput.magnitude > 0.5f;


    protected GroundedState(PlayerFSM owner, StateMachine<PlayerFSM> machine) : base(owner, machine) { }

    public override void Exit()
    {
        smoothInputValue = Vector2.zero;
        smoothInputVelocity = Vector2.zero;
    }

    protected void StandStill()
    {
        owner.SoundManager.StopFootstepSound();
        owner.Movement.ModifyVelocity(0f);
    }

    protected void StartMoving(MovementSettings settings)
    {
        owner.SoundManager.PlayFootstepSound();
        smoothInputValue = MoveInput;
        owner.Movement.ModifyVelocity(settings.MovSpeed);
    }

    // Moves and turns the player relative to the camera
    protected void Move(MovementSettings settings, float footstepCadence = 1f)
    {
        smoothInputValue = Vector2.SmoothDamp(smoothInputValue, MoveInput, ref smoothInputVelocity, settings.SmoothTime);

        Vector3 movDirection = owner.CameraPivot.TransformDirection(new Vector3(smoothInputValue.x, 0f, smoothInputValue.y));

        if (movDirection != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(movDirection, Vector3.up);
            owner.transform.rotation = Quaternion.Slerp(
                owner.transform.rotation, targetRotation, Time.deltaTime * settings.RotationSpeed);
        }

        owner.Movement.SetMovementDirection(movDirection);
        owner.SoundManager.SetActualVelocity(owner.Movement.ActualVelocity.magnitude * footstepCadence);
    }

    protected bool TryJump()
    {
        if (!owner.Controls.Gameplay.Jump.WasPressedThisFrame())
            return false;

        owner.ChangeState(PlayerStates.Jump);
        return true;
    }

    protected bool TryCrouch()
    {
        if (!owner.Controls.Gameplay.Crouch.IsPressed())
            return false;

        owner.ChangeState(PlayerStates.CrouchIdle);
        return true;
    }

    protected bool TryBell()
    {
        if (!owner.Controls.Gameplay.MoveBell.IsPressed() || !owner.Controls.Gameplay.BellOut.IsPressed())
            return false;

        owner.ChangeState(PlayerStates.BellIdle);
        return true;
    }

    // Stays crouched while there is no room to stand up or during the cooldown
    protected bool TryStandUp()
    {
        if (owner.Controls.Gameplay.Crouch.IsPressed() || !owner.CharacterCrouch.ChangeCrouchState())
            return false;

        owner.Animator.SetBool("Crouch", false);
        owner.ChangeState(PlayerStates.Idle);
        return true;
    }
}
