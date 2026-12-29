using System.Collections;
using UnityEngine;

/// <summary>Toggles the crouch state, resizing the controller and optionally changing the movement speed.</summary>
[RequireComponent(typeof(CharacterFloorMovement), typeof(CharacterGravitable), typeof(CharacterController))]
public class CharacterCrouch : MonoBehaviour
{
    public bool Crouched { get; protected set; }

    [Tooltip("Controller height while crouched. 0 uses half of the standing height.")]
    [SerializeField] float crouchHeight;
    [Tooltip("Keeps the base of the capsule in place, for characters seen from outside. If disabled, the center stays put.")]
    [SerializeField] bool keepFeetInPlace;
    [Tooltip("Speed while crouched. 0 leaves the speed untouched.")]
    [SerializeField] float crouchedVelocity = 1f;
    [Tooltip("Minimum seconds between changes")]
    [SerializeField] float cooldown;
    [SerializeField] LayerMask ceilingLayer = ~0;

    protected CharacterFloorMovement floorMovement;
    protected CharacterGravitable charGravitable;
    protected CharacterController charController;

    protected float originalHeight;

    private Vector3 originalCenter;
    private bool canChange = true;


    protected virtual void Awake()
    {
        floorMovement = GetComponent<CharacterFloorMovement>();
        charGravitable = GetComponent<CharacterGravitable>();
        charController = GetComponent<CharacterController>();
    }

    protected virtual void Start()
    {
        originalHeight = charController.height;
        originalCenter = charController.center;
    }

    /// <summary>Crouches or stands up. Returns false during the cooldown or if there is no room to stand up.</summary>
    public bool ChangeCrouchState()
    {
        if (!canChange || (Crouched && !CanStandUp()))
            return false;

        Crouched = !Crouched;
        Resize(Crouched ? GetCrouchHeight() : originalHeight);
        ChangeVelocity();

        if (cooldown > 0f)
            StartCoroutine(Cooldown());

        return true;
    }

    private void Resize(float height)
    {
        float halfDifference = (originalHeight - height) / 2f;
        charController.height = height;

        if (keepFeetInPlace)
            charController.center = originalCenter - Vector3.up * halfDifference;
        else
            // The center stays put, so the collider bottom moves; the ground check follows it
            charGravitable.SetGroundCheckOffset(halfDifference);
    }

    private void ChangeVelocity()
    {
        if (crouchedVelocity <= 0f)
            return;

        if (Crouched)
            floorMovement.ModifyVelocity(crouchedVelocity);
        else
            floorMovement.ResetVelocity();
    }

    // Sweeps the top of the capsule upward, over the height it gains when standing up
    private bool CanStandUp()
    {
        float radius = charController.radius * 0.95f;
        Vector3 topSphereCenter = transform.TransformPoint(
            charController.center + Vector3.up * (charController.height / 2f - charController.radius));
        float difference = originalHeight - charController.height;
        float distance = (keepFeetInPlace ? difference : difference / 2f) + charController.skinWidth;

        return !Physics.SphereCast(
            topSphereCenter, radius, transform.up, out _, distance, ceilingLayer, QueryTriggerInteraction.Ignore);
    }

    private float GetCrouchHeight()
    {
        return crouchHeight > 0f ? crouchHeight : originalHeight / 2f;
    }

    private IEnumerator Cooldown()
    {
        canChange = false;
        yield return new WaitForSeconds(cooldown);
        canChange = true;
    }
}
