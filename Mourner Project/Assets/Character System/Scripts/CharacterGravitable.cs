using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Probes for floor contact and supplies a per-tick vertical displacement to the character motor.
/// </summary>
[RequireComponent(typeof(CharacterController), typeof(CharacterMovement))]
public class CharacterGravitable : MonoBehaviour
{
    public bool IsGrounded { get; private set; }
    public event Action OnLanded;

    [SerializeField] LayerMask groundLayer;
    [SerializeField] float gravity = -9.8f;

    private CharacterController characterController;
    private CharacterMovement characterMovement;
    private CheckGrounded grounded;

    private float characterVelocity;
    private bool lastFrameGrounded;

    void Awake()
    {
        characterController = GetComponent<CharacterController>();
        characterMovement = GetComponent<CharacterMovement>();
        grounded = new CheckGrounded(transform, groundLayer, characterController.skinWidth + 0.05f, characterController.radius);
    }

    void FixedUpdate()
    {
        IsGrounded = grounded.IsGrounded();

        if (IsGrounded && characterVelocity < 0)
            characterVelocity = 0;
        
        // Integrate gravity into velocity, then convert that velocity to the displacement consumed by CharacterMovement.
        characterVelocity += gravity * Time.fixedDeltaTime;
        characterMovement.SetVerticalVelocity(characterVelocity * Time.fixedDeltaTime);

        // Landing signals the change from airborne to grounded. Listeners can switch states during this callback.
        if (!lastFrameGrounded && IsGrounded)
        {
            Debug.Log("Landed");
            OnLanded?.Invoke();

            if (characterVelocity > 0)
                characterVelocity = 0;
        }

        lastFrameGrounded = IsGrounded;
    }

    void OnDrawGizmos()
    {
        grounded?.DrawSphereGizmos();
    }

    public void AddVerticalVelocity(float velocity)
    {
        characterVelocity += velocity;
    }

    public RaycastHit GetGroundHit()
    {
        return grounded.GetLastHit();
    }
}
