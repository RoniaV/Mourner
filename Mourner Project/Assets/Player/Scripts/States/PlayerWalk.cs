using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

/// <summary>
/// Uses the walking profile and checks requests to run, jump, crouch or control the bell.
/// </summary>
public class PlayerWalk : MovementState
{
    private WalkSettings walkSettings;
    private CharacterAim characterAim;

    public PlayerWalk( FSM fSM,
        WalkSettings walkSettings,
        PlayerControls playerControls,
        Transform player,
        CharacterFloorMovement characterFloorMovement,
        Transform camera,
        CharacterAim characterAim,
        PlayerSoundManager soundManager
        ) : base(fSM, walkSettings, playerControls, player, characterFloorMovement, camera, soundManager) 
    {
        this.walkSettings = walkSettings;
        this.characterAim = characterAim;
    }

    public override void EnterState()
    {
        base.EnterState();
        Debug.Log("Enter Walk State");
    }

    public override void ExitState()
    {
        base.ExitState();
        Debug.Log("Exit Walk State");
    }

    public override void FixedUpdateState()
    {

    }

    public override void UpdateState()
    {
        base.UpdateState();

        characterAim.RotateCharacter(playerControls.Gameplay.Aim.ReadValue<Vector2>());

        // Resolve low movement input or a run request before checking the action inputs.
        if (inputValue.magnitude < 0.5f)
        {
            fSM.ChangeState((int)PlayerStates.Idle);
        }
        // A held run input swaps to the running movement profile.
        else if(playerControls.Gameplay.Run.IsPressed())
        {
            fSM.ChangeState((int)PlayerStates.Running);
        }
        else if (playerControls.Gameplay.Jump.WasPressedThisFrame())
        {
            fSM.ChangeState((int)PlayerStates.Jump);
        }
        else if (playerControls.Gameplay.Crouch.IsPressed())
        {
            fSM.ChangeState((int)PlayerStates.CrouchIdle);
        }
        else if (playerControls.Gameplay.MoveBell.IsPressed()
            && playerControls.Gameplay.BellOut.IsPressed())
        {
            fSM.ChangeState((int)PlayerStates.BellIdle);
        }
    }
}
