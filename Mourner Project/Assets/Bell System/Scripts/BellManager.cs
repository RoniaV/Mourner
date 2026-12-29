using System;
using UnityEngine;
using Random = UnityEngine.Random;

/// <summary>Controls the bell hand and clapper, plays the ring sounds and raises the bell events.</summary>
[RequireComponent(typeof(AudioSource))]
public class BellManager : MonoBehaviour
{
    public static event Action OnBellRing;
    public static event Action OnHandOut;
    public static event Action OnHandIn;

    public Transform Bell => bell;

    [SerializeField] HandIK handIK;
    [SerializeField] CheckCollisionForce checkCollision;
    [Header("Hand Settings")]
    [SerializeField] Transform handGoal;
    [Tooltip("Units the hand moves per unit of mouse delta")]
    [SerializeField] float movementSensitivity = 0.005f;
    [SerializeField] float maxHandMovement = 0.75f;
    [SerializeField] float forwardMovMultiplier = 0.5f;
    [Header("Bell Settings")]
    [SerializeField] Transform bell;
    [SerializeField] Rigidbody clapperRigidbody;
    [Header("Ring Settings")]
    [SerializeField] AudioClip[] bellSounds;

    private AudioSource audioSource;
    private bool handOut;
    private Vector3 originalHandPosition;
    private Vector3 pendingMovement;


    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void OnEnable()
    {
        checkCollision.OnCollisionDone += BellCollision;
    }

    void Start()
    {
        originalHandPosition = handGoal.localPosition;
        // The center of mass below the pivot tunes the swing
        clapperRigidbody.centerOfMass = new Vector3(0f, -0.26f, 0f);
        SetBellActive(false);
    }

    void Update()
    {
        if (handOut)
            ApplyHandMovement();
    }

    void OnDisable()
    {
        checkCollision.OnCollisionDone -= BellCollision;
    }

    public void PutHandOut()
    {
        handOut = true;
        handIK.SetWeightGoal(1f);
        OnHandOut?.Invoke();
    }

    public void PutHandIn()
    {
        handOut = false;
        pendingMovement = Vector3.zero;
        handIK.SetWeightGoal(0f);
        OnHandIn?.Invoke();
    }

    /// <summary>Frees the clapper so it reacts to physics, or attaches it back to the bell.</summary>
    public void SetBellActive(bool active)
    {
        clapperRigidbody.isKinematic = !active;
        clapperRigidbody.transform.parent = active ? null : bell;

        if (!active)
            clapperRigidbody.transform.rotation = Quaternion.identity;
    }

    // The vertical input moves the hand both up and forward
    public void MoveHand(Vector2 delta)
    {
        if (!handOut)
            return;

        pendingMovement = new Vector3(delta.x, delta.y * forwardMovMultiplier, delta.y * forwardMovMultiplier);
    }

    // The input is a mouse delta: it is applied once and isn't scaled by deltaTime
    private void ApplyHandMovement()
    {
        Vector3 position = handGoal.localPosition + pendingMovement * movementSensitivity;
        pendingMovement = Vector3.zero;

        float depthRange = maxHandMovement * forwardMovMultiplier;

        position.x = Mathf.Clamp(position.x, originalHandPosition.x - maxHandMovement, originalHandPosition.x + maxHandMovement);
        position.y = Mathf.Clamp(position.y, originalHandPosition.y - depthRange, originalHandPosition.y + depthRange);
        position.z = Mathf.Clamp(position.z, originalHandPosition.z - depthRange, originalHandPosition.z + depthRange);

        handGoal.localPosition = position;
    }

    private void BellCollision()
    {
        audioSource.clip = bellSounds[Random.Range(0, bellSounds.Length)];
        audioSource.Play();
        OnBellRing?.Invoke();
    }
}
