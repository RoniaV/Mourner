using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Smooths the requested horizontal speed and applies the combined displacement through a CharacterController.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class CharacterMovement : MonoBehaviour
{
    // This reports the commanded velocity before the controller resolves collisions.
    public Vector3 ActualVelocity { get { return movementDirection * actualVelocity; } }
    public float VerticalVelocity { get { return verticalVelocity; } }

    [Header("Movement Settings")]
    [SerializeField] protected float velocity = 2f;
    [SerializeField] protected float smoothTime = 0.3f;

    protected CharacterController charController;

    protected Vector3 movementDirection;
    protected float actualVelocity;
    protected float desiredVelocity;
    protected float dampVel = 0;
    protected float verticalVelocity;

    protected virtual void Awake()
    {
        charController = GetComponent<CharacterController>();
    }

    protected virtual void Start()
    {
        actualVelocity = velocity;
    }

    protected virtual void FixedUpdate()
    {
        float smoothVel = desiredVelocity * movementDirection.magnitude;
        actualVelocity = Mathf.SmoothDamp(actualVelocity, smoothVel, ref dampVel, smoothTime);

        Vector3 movement = movementDirection * actualVelocity * Time.fixedDeltaTime;
        movement.y += verticalVelocity;
        
        charController.Move(movement);
    }

    public void SetMovementDirection(Vector3 direction)
    {
        //Debug.Log("Set Movement Direction: " + direction);
        movementDirection = direction;
    }

    public void SetVelocity(float newVel)
    {
        //Debug.Log("Set Velocity: " + newVel);
        desiredVelocity = newVel;
    }

    // The gravity component supplies displacement for one physics tick, already scaled by the timestep.
    public void SetVerticalVelocity(float velocity)
    {
        verticalVelocity = velocity;
    }

    public void SetSmoothTime(float time)
    {
        smoothTime = time;
    }
}
