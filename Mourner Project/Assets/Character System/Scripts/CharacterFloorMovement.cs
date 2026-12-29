using UnityEngine;

/// <summary>Floor movement that projects the movement direction onto walkable ground and can slide on steep ground.</summary>
[RequireComponent(typeof(CharacterGravitable))]
public class CharacterFloorMovement : CharacterMovement
{
    [Tooltip("The maximum slope degree a character can walk")]
    [SerializeField] [Range(0f, 90f)] float maxSlope = 30f;
    [Tooltip("Sliding speed on ground steeper than the maximum slope. 0 disables sliding.")]
    [SerializeField] float slopeFallVelocity;

    protected CharacterGravitable characterGravitable;


    protected override void Awake()
    {
        base.Awake();
        characterGravitable = GetComponent<CharacterGravitable>();
    }

    protected override void FixedUpdate()
    {
        float targetVelocity = currentVelocity;
        RaycastHit groundHit = characterGravitable.GetGroundHit();

        if (IsGroundWalkable(groundHit))
            movementDirection = ProjectMovementOnGround(movementDirection, groundHit.normal);
        else if (slopeFallVelocity > 0f && characterGravitable.IsGrounded)
        {
            movementDirection = Vector3.ProjectOnPlane(Vector3.down, groundHit.normal);
            targetVelocity = slopeFallVelocity;
        }

        Debug.DrawLine(transform.position, transform.position + (movementDirection * 2f), Color.blue);

        Move(targetVelocity);
    }

    // Keeps the input magnitude, so slopes don't slow the character down
    protected Vector3 ProjectMovementOnGround(Vector3 movement, Vector3 groundNormal)
    {
        return Vector3.ProjectOnPlane(movement, groundNormal).normalized * Mathf.Min(movement.magnitude, 1f);
    }

    protected bool IsGroundWalkable(RaycastHit groundHit)
    {
        if (groundHit.collider == null)
            return false;

        Debug.DrawRay(groundHit.point, groundHit.normal, Color.red);

        // Walkable when the normal's Y is at least cos(maxSlope)
        return groundHit.normal.y >= Mathf.Cos(maxSlope * Mathf.Deg2Rad);
    }
}
