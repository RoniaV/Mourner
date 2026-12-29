using System;
using UnityEngine;

/// <summary>Applies gravity to a CharacterController, tracks whether it is grounded and notifies landings.</summary>
[RequireComponent(typeof(CharacterController))]
public class CharacterGravitable : MonoBehaviour
{
    public event Action OnLanded;

    public bool IsGrounded { get; private set; }
    public float Gravity => gravity;

    [SerializeField] LayerMask groundLayer;
    [SerializeField] float gravity = -9.8f;

    private CharacterController characterController;
    private CharacterMovement characterMovement;
    private CheckGrounded checkGrounded;

    private float verticalVelocity;
    private bool airborne = true;


    void Awake()
    {
        characterController = GetComponent<CharacterController>();
        characterMovement = GetComponent<CharacterMovement>();
        checkGrounded = new CheckGrounded(
            transform, groundLayer, characterController.skinWidth + 0.05f, characterController.radius);
    }

    void FixedUpdate()
    {
        IsGrounded = checkGrounded.IsGrounded();

        bool falling = verticalVelocity <= 0f;

        // Cancel the accumulated fall velocity on landing
        if (IsGrounded && verticalVelocity < 0f)
            verticalVelocity = 0f;

        verticalVelocity += gravity * Time.fixedDeltaTime;
        ApplyDisplacement(verticalVelocity * Time.fixedDeltaTime);

        CheckLanding(falling);
    }

    public void AddVerticalVelocity(float velocity)
    {
        verticalVelocity += velocity;

        if (velocity > 0f)
            airborne = true;
    }

    public RaycastHit GetGroundHit()
    {
        return checkGrounded.GetLastHit();
    }

    public void SetGroundCheckOffset(float offset)
    {
        checkGrounded.OriginOffset = offset;
    }

    // With a CharacterMovement, it applies the displacement together with its own movement
    private void ApplyDisplacement(float displacement)
    {
        if (characterMovement != null && characterMovement.isActiveAndEnabled)
            characterMovement.SetVerticalDisplacement(displacement);
        else
            characterController.Move(Vector3.up * displacement);
    }

    // Waiting until it falls also covers a jump stopped by a low ceiling, which never leaves the ground range
    private void CheckLanding(bool falling)
    {
        if (!IsGrounded)
            airborne = true;
        else if (airborne && falling)
        {
            airborne = false;
            OnLanded?.Invoke();
        }
    }

    void OnDrawGizmos()
    {
        checkGrounded?.DrawSphereGizmos();
    }
}
