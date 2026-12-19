using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Extends the custom velocity accumulator with gravity while airborne and clears motion on ground contact.
/// </summary>
public class GravitableObject : PhysicObject
{
    [SerializeField] Vector3 gravity = new Vector3(0, -9.8f, 0);
    [SerializeField] LayerMask groundLayer;

    private CheckGrounded grounded;

    protected virtual void Awake()
    {
        grounded = new CheckGrounded(transform, groundLayer);
    }

    protected override void FixedUpdate()
    {
        if (!grounded.IsGrounded())
            acceleration += gravity * Time.deltaTime;
        else
        {
            acceleration = Vector3.zero;
            velocity = Vector3.zero;
        }
        // Integrate velocity after updating the acceleration for this tick.
        base.FixedUpdate();
    }
}
