using System.Collections;
using UnityEngine;

/// <summary>Turns the player towards the camera direction and then gives the aim input to the bell.</summary>
public class BellIdle : State<PlayerFSM>
{
    private readonly BellIdleSettings settings;

    private Coroutine turnCoroutine;
    private bool turned;
    private Vector3 startCameraDir;


    public BellIdle(PlayerFSM owner, StateMachine<PlayerFSM> machine, BellIdleSettings settings) : base(owner, machine)
    {
        this.settings = settings;
    }

    public override void Enter()
    {
        // Horizontal view direction before switching to the bell camera
        startCameraDir = Vector3.ProjectOnPlane(Camera.main.transform.forward, Vector3.up).normalized;

        owner.Movement.ModifyVelocity(GetStepVelocity());
        owner.Movement.SetMovementDirection(startCameraDir);
        owner.CharacterAim.SetAimInput(Vector2.zero);

        owner.BellCamera.SetActive(true);

        turnCoroutine = owner.StartCoroutine(TurnCoroutine());
    }

    public override void Exit()
    {
        // Stopped first so it can't activate the bell after leaving the state
        owner.StopCoroutine(turnCoroutine);

        owner.BellManager.SetBellActive(false);
        owner.BellCamera.SetActive(false);
        turned = false;
    }

    public override void Update()
    {
        if (!turned)
            return;

        owner.BellManager.MoveHand(owner.Controls.Gameplay.Aim.ReadValue<Vector2>());

        if (!owner.Controls.Gameplay.MoveBell.IsPressed() || !owner.Controls.Gameplay.BellOut.IsPressed())
            owner.ChangeState(PlayerStates.Idle);
    }

    private IEnumerator TurnCoroutine()
    {
        Quaternion targetRotation = Quaternion.LookRotation(startCameraDir, Vector3.up);
        Vector3 movDirection = startCameraDir;
        Vector3 smoothDirVelocity = Vector3.zero;

        do
        {
            owner.transform.rotation = Quaternion.Slerp(owner.transform.rotation, targetRotation, Time.deltaTime * settings.TurnSpeed);
            movDirection = Vector3.SmoothDamp(movDirection, Vector3.zero, ref smoothDirVelocity, settings.SmoothTime);
            owner.Movement.SetMovementDirection(movDirection);
            yield return null;
        }
        while (Quaternion.Angle(owner.transform.rotation, targetRotation) > 1f);

        turned = true;
        owner.transform.rotation = targetRotation;
        owner.Movement.ModifyVelocity(0f);
        owner.SoundManager.StopFootstepSound();
        owner.BellManager.SetBellActive(true);
    }

    // The further the player has to turn, the bigger the step taken while turning
    private float GetStepVelocity()
    {
        float dot = Vector3.Dot(startCameraDir, owner.transform.forward);

        return Mathf.Lerp(0f, settings.StepVel, Mathf.InverseLerp(1f, -1f, dot));
    }
}
