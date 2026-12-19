using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Shares camera-relative locomotion and speed-based footstep updates between ground movement states.
/// </summary>
public class MovementState : State
{
    protected MovementSettings movSettings;
    protected PlayerControls playerControls;
    protected Transform player;
    protected CharacterFloorMovement characterFloorMovement;
    protected Transform camera;
    protected PlayerSoundManager soundManager;

    protected Vector2 inputValue = Vector2.zero;
    protected Vector2 smoothInputValue = Vector2.zero;
    protected Vector2 smoothInputVelocity;
    protected Vector3 movDirection = Vector3.zero;

    public MovementState(FSM fSM,
        MovementSettings movSettings,
        PlayerControls playerControls,
        Transform player,
        CharacterFloorMovement characterFloorMovement,
        Transform camera,
        PlayerSoundManager soundManager
        ) : base(fSM)
    {
        this.movSettings = movSettings;
        this.playerControls = playerControls;
        this.player = player;
        this.characterFloorMovement = characterFloorMovement;
        this.camera = camera;
        this.soundManager = soundManager;
    }

    public override void EnterState()
    {
        // Start or retain the footstep loop and seed input smoothing from the current input when entering a moving state.
        soundManager.PlayFootstepSound();
        smoothInputValue = playerControls.Gameplay.Move.ReadValue<Vector2>();
        characterFloorMovement.SetVelocity(movSettings.MovSpeed);
    }

    public override void ExitState()
    {
        smoothInputValue = Vector2.zero;
        smoothInputVelocity = Vector2.zero;
    }

    public override void FixedUpdateState()
    {
        
    }

    public override void UpdateState()
    {
        // Get and smooth input
        inputValue = playerControls.Gameplay.Move.ReadValue<Vector2>();
        smoothInputValue = Vector2.SmoothDamp(smoothInputValue, inputValue, ref smoothInputVelocity, movSettings.SmoothTime);

        // Transform the smoothed input from the camera reference frame to world space.
        movDirection.x = smoothInputValue.x;
        movDirection.z = smoothInputValue.y;
        Vector3 fixedDir = camera.TransformDirection(movDirection);

        // Face the direction of travel while the motor receives the same direction as a movement request.
        if (fixedDir != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(fixedDir, Vector3.up);

            // Smoothly rotate towards the target rotation
            player.rotation = Quaternion.Slerp(player.rotation, targetRotation, Time.deltaTime * movSettings.RotationSpeed);
        }

        characterFloorMovement.SetMovementDirection(fixedDir);

        soundManager.SetActualVelocity(characterFloorMovement.ActualVelocity.magnitude);
    }

    //Turn based on dot product
        ////Get input
        //inputValue = playerControls.Gameplay.Move.ReadValue<Vector2>();
        //Debug.Log("Input Value: " + inputValue);

        ////Transform input into movement diretion
        //movDirection.x = inputValue.x;
        //movDirection.z = inputValue.y;
        //Vector3 fixedDir = camera.TransformDirection(movDirection);
        //Debug.Log("Fixed Dir: " + fixedDir);

        //float dotProduct = Vector3.Dot(fixedDir, player.forward);

        //Debug.Log("Dot Product: " + dotProduct);
        //if(dotProduct < movSettings.DotProductThreshold)
        //{
        //    fixedDir = fixedDir + player.right;
        //}

        //smoothDirection = Vector2.SmoothDamp(smoothDirection, fixedDir, ref smoothInputVelocity, movSettings.SmoothTime);

        ////Set mov and aim directions
        //if (fixedDir != Vector3.zero)
        //    player.rotation = Quaternion.LookRotation(smoothDirection, Vector3.up);
        //characterFloorMovement.SetMovementDirection(smoothDirection.normalized);
}
