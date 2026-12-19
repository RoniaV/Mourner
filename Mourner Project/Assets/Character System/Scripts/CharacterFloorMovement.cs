using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Extends controller movement with ground-normal projection and downhill sliding.
/// </summary>
[RequireComponent(typeof(CharacterGravitable))]
public class CharacterFloorMovement : CharacterMovement
{
    [Header("Slope Settings")]
    [Tooltip("The maximum slope degree a character can walk")]
    [SerializeField] [Range(0, 90)] float maxSlope = 45f;
    [SerializeField] float slopeFallVelocity = 1.5f;

    protected CharacterGravitable characterGravitable;

    protected override void Awake()
    {
        base.Awake();
        characterGravitable = GetComponent<CharacterGravitable>();
    }

    protected override void FixedUpdate()
    {
        RaycastHit groundHit = characterGravitable.GetGroundHit();
        Vector3 movement = Vector3.zero;

        // A walkable surface constrains the requested movement to its tangent plane.
        if (IsOnSlope(groundHit) && characterGravitable.IsGrounded)
        {
            //Get projected movement direction
            movementDirection = Vector3.ProjectOnPlane(movementDirection, groundHit.normal);

            //Draw debug line
            Debug.DrawLine(transform.position, transform.position + (movementDirection.normalized * 2), Color.blue);

            //Get smooth velocity
            SetActualVelocity();

            //... set actual movement based on direction and velocity
            movement = movementDirection * actualVelocity * Time.fixedDeltaTime;
            movement.y += verticalVelocity;
        }
        // On steep ground, project the down vector onto the surface to get a slide direction.
        else if(!IsOnSlope(groundHit) && characterGravitable.IsGrounded)
        {
            //Get projected movement direction
            movementDirection = Vector3.ProjectOnPlane(Vector3.down, groundHit.normal);

            //Draw debug line
            Debug.DrawLine(transform.position, transform.position + (movementDirection.normalized * 2), Color.blue);

            //Get smooth velocity
            float goalVel = slopeFallVelocity * movementDirection.magnitude;
            actualVelocity = Mathf.SmoothDamp(actualVelocity, goalVel, ref dampVel, smoothTime);

            //... set actual movement based on direction and velocity
            movement = movementDirection * actualVelocity * Time.fixedDeltaTime;
            movement.y += verticalVelocity;
        }
        // In the air, preserve the movement direction supplied by the active state.
        else
        {
            //Draw debug line
            Debug.DrawLine(transform.position, transform.position + (movementDirection.normalized * 2), Color.blue);

            //Get smooth velocity
            SetActualVelocity();

            //... set actual movement based on direction and velocity
            movement = movementDirection * actualVelocity * Time.fixedDeltaTime;
            movement.y += verticalVelocity;
        }

        // All three branches produce a displacement for this physics tick.
        charController.Move(movement);
    }

    private Vector3 ProjectDirectionOnGround(Vector3 movement)
    {
        RaycastHit groundHit = characterGravitable.GetGroundHit();

        if (IsOnSlope(groundHit))
            return Vector3.ProjectOnPlane(movement, groundHit.normal);
        else
            return movement;
    }

    private bool IsOnSlope(RaycastHit groundHit)
    {
        if (groundHit.collider != null)
        {
            //Check slope
            Vector3 localNormal = groundHit.normal.normalized;
            float angle = Vector3.Angle(Vector3.up, localNormal);
            bool isOnValidSlope = angle < maxSlope; //&& angle != 0;

            Debug.DrawRay(groundHit.transform.position, localNormal, Color.red);
            return isOnValidSlope;
        }
        else
        {
            //Debug.Log("Not grounded");
            return false;
        }
    }

    private void SetActualVelocity()
    {
        float goalVel = desiredVelocity * movementDirection.magnitude;
        actualVelocity = Mathf.SmoothDamp(actualVelocity, goalVel, ref dampVel, smoothTime);
    }
}
