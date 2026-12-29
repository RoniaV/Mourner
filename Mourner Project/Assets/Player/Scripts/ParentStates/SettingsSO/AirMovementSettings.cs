using UnityEngine;

/// <summary>Tuning for the air states.</summary>
public class AirMovementSettings : ScriptableObject
{
    [Tooltip("Approximate time the takeoff momentum takes to fade out")]
    [SerializeField] float inertia = 0.5f;

    public float Inertia => inertia;
}
