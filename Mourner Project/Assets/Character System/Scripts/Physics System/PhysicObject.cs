using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Stores acceleration and integrates it into velocity for the transform-driven physics components.
/// </summary>
public class PhysicObject : MonoBehaviour
{
    [SerializeField] protected float mass = 1;

    protected Vector3 acceleration;
    protected Vector3 velocity;

    protected virtual void FixedUpdate()
    {
        velocity += acceleration * Time.fixedDeltaTime;
    }

    public void AddForce(Vector3 force)
    {
        // Applied forces accumulate here until a derived component clears acceleration.
        acceleration += force / mass;
    }
}
