using UnityEngine;

/// <summary>Turn and step settings used when taking control of the bell.</summary>
[CreateAssetMenu(fileName = "Bell Idle Settings", menuName = "PlayerStates Settings/Bell Idle Settings")]
public class BellIdleSettings : ScriptableObject
{
    [SerializeField] float turnSpeed;
    [SerializeField] float stepVel;
    [SerializeField] float smoothTime;

    public float TurnSpeed => turnSpeed;
    public float StepVel => stepVel;
    public float SmoothTime => smoothTime;
}
