using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Defines the Idle tuning asset. PlayerIdle currently receives the asset without reading its turn or smoothing values.
/// </summary>
[CreateAssetMenu(fileName = "Idle Settings", menuName = "PlayerStates Settings/Idle Settings")]
public class IdleSettings : ScriptableObject
{
    [SerializeField] float turnSpeed;
    [SerializeField] float smoothTime;

    public float TurnSpeed { get { return turnSpeed; } }
    public float SmoothTime { get { return smoothTime; } }
}
