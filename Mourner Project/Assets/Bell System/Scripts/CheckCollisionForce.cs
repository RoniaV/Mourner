using System;
using UnityEngine;

/// <summary>Raises an event for collisions faster than the threshold.</summary>
public class CheckCollisionForce : MonoBehaviour
{
    public event Action OnCollisionDone;

    [SerializeField] float collisionForceThreshold = 0.1f;


    void OnCollisionEnter(Collision collision)
    {
        if (collision.relativeVelocity.magnitude > collisionForceThreshold)
            OnCollisionDone?.Invoke();
    }
}
