using UnityEngine;

/// <summary>Movement settings of the crouch walk state.</summary>
[CreateAssetMenu(fileName = "CrouchWalkSettings", menuName = "PlayerStates Settings/CrouchWalkSettings")]
public class CrouchWalkSettings : MovementSettings
{
    [Tooltip("Speeds up the footsteps to match the crouch animation")]
    [SerializeField] float footstepCadence = 2.2f;

    public float FootstepCadence => footstepCadence;
}
