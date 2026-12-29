using UnityEngine;

/// <summary>Speed, input smoothing and turn rate of a ground movement state.</summary>
public class MovementSettings : ScriptableObject
{
    [SerializeField] float movementSpeed;
    [SerializeField] float smoothTime;
    [SerializeField] float rotationSpeed;

    public float MovSpeed => movementSpeed;
    public float SmoothTime => smoothTime;
    public float RotationSpeed => rotationSpeed;
}
