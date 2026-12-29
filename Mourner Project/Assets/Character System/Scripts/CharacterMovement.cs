using System.Collections;
using UnityEngine;

/// <summary>Moves a CharacterController along a direction at a modifiable speed, with optional speed smoothing.</summary>
[RequireComponent(typeof(CharacterController))]
public class CharacterMovement : MonoBehaviour
{
    // Commanded velocity, before the controller resolves collisions
    public Vector3 ActualVelocity => movementDirection * smoothedVelocity;

    [Header("Movement Settings")]
    [SerializeField] protected float velocity = 2f;
    [Tooltip("Approximate time to reach a new speed. 0 changes the speed instantly.")]
    [SerializeField] protected float smoothTime;

    protected CharacterController charController;

    protected Vector3 movementDirection;
    protected float currentVelocity;

    private float smoothedVelocity;
    private float smoothingVelocity;
    private float verticalDisplacement;
    private Coroutine velocityCoroutine;


    protected virtual void Awake()
    {
        charController = GetComponent<CharacterController>();
        // Set in Awake so a speed modified from another script's Start isn't overwritten
        currentVelocity = velocity;
    }

    protected virtual void FixedUpdate()
    {
        Move(currentVelocity);
    }

    public void SetMovementDirection(Vector3 direction)
    {
        movementDirection = direction;
    }

    // Vertical displacement of one physics step, so gravity and movement share a single Move call
    public void SetVerticalDisplacement(float displacement)
    {
        verticalDisplacement = displacement;
    }

    // A non-zero duration restores the default velocity after that many seconds
    public void ModifyVelocity(float newVelocity, float duration = 0f)
    {
        CancelVelocityReset();
        currentVelocity = newVelocity;

        if (duration != 0f)
            velocityCoroutine = StartCoroutine(ResetVelocityAfterDelay(duration));
    }

    public void ResetVelocity()
    {
        CancelVelocityReset();
        currentVelocity = velocity;
    }

    protected void Move(float targetVelocity)
    {
        if (smoothTime > 0f)
        {
            // The input magnitude is part of the goal, so the character accelerates again after stopping
            float goal = targetVelocity * movementDirection.magnitude;
            smoothedVelocity = Mathf.SmoothDamp(smoothedVelocity, goal, ref smoothingVelocity, smoothTime);
        }
        else
            smoothedVelocity = targetVelocity;

        Vector3 movement = movementDirection * smoothedVelocity * Time.fixedDeltaTime;
        movement.y += verticalDisplacement;

        charController.Move(movement);
    }

    protected IEnumerator ResetVelocityAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        currentVelocity = velocity;
        velocityCoroutine = null;
    }

    private void CancelVelocityReset()
    {
        if (velocityCoroutine == null)
            return;

        StopCoroutine(velocityCoroutine);
        velocityCoroutine = null;
    }
}
