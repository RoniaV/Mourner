using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Coordinates the hand target, physical bell clapper, audio and events used by the vision mechanic.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class BellManager : MonoBehaviour
{
    public static event Action OnBellRing;
    public static event Action OnHandOut;
    public static event Action OnHandIn;

    [SerializeField] HandIK handIK;
    [SerializeField] CheckCollisionForce checkCollision;
    [SerializeField] float movementSensitivity = 1f;
    [Header("Hand Settings")]
    [SerializeField] Transform handGoal;
    [SerializeField] float maxHandMovement = 0.75f;
    [SerializeField] float forwardMovMultiplier = 0.5f;
    [Header("Bell Settings")]
    [SerializeField] Transform bell;
    [SerializeField] Rigidbody bellCyllinderRB;
    [Header("Ring Settings")]
    [SerializeField] AudioClip[] bellSounds;

    AudioSource audioSource;

    private bool handOut = false;
    private Vector3 originalHandPosition;
    private Vector3 handDirection;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Start()
    {
        // Use the scene-assigned hand goal as the center of the movement limits.
        originalHandPosition = handGoal.localPosition;

        // Offset the clapper mass below its pivot to tune its swing.
        bellCyllinderRB.centerOfMass = new Vector3(0, -0.26f, 0);
        SetBellActive(false);
    }

    void OnEnable()
    {
        checkCollision.OnCollisionDone += BellCollision;
    }

    void OnDisable()
    {
        checkCollision.OnCollisionDone -= BellCollision;
    }

    void Update()
    {
        if (handOut)
        {
            // Treat the cached input as a rate of movement in the hand target parent space.
            Vector3 handLocalPosition = handGoal.localPosition;
            handLocalPosition.x += handDirection.x * movementSensitivity * Time.deltaTime;
            handLocalPosition.y += handDirection.y * movementSensitivity * Time.deltaTime;
            handLocalPosition.z += handDirection.z * movementSensitivity * Time.deltaTime;

            // Constrain the hand around its starting pose, with a tighter range on Y and Z.
            handLocalPosition.x = 
                Mathf.Clamp(handLocalPosition.x, originalHandPosition.x - maxHandMovement, originalHandPosition.x + maxHandMovement);

            handLocalPosition.y =
                Mathf.Clamp(handLocalPosition.y,
                originalHandPosition.y - maxHandMovement * forwardMovMultiplier,
                originalHandPosition.y + maxHandMovement * forwardMovMultiplier);

            handLocalPosition.z =
                Mathf.Clamp(handLocalPosition.z,
                originalHandPosition.z - maxHandMovement * forwardMovMultiplier,
                originalHandPosition.z + maxHandMovement * forwardMovMultiplier);

            //Set hand goal local position
            handGoal.localPosition = handLocalPosition;
        }
    }

    public void PutHandOut()
    {
        Debug.Log("PutHandOut");

        handOut = true;
        handIK.SetWeightGoal(1f);

        OnHandOut?.Invoke();
    }

    public void PutHandIn()
    {
        Debug.Log("PutHandIn");

        handOut = false;
        handIK.SetWeightGoal(0f);

        OnHandIn?.Invoke();
    }

    public void SetBellActive(bool active)
    {
        // Free the clapper to respond to physics while ringing. Reparent it to the bell when it is inactive.
        if (active)
        {
            bellCyllinderRB.isKinematic = false;
            bellCyllinderRB.transform.parent = null;
        }
        else
        {
            bellCyllinderRB.isKinematic = true;
            bellCyllinderRB.transform.parent = bell;
            bellCyllinderRB.transform.rotation = Quaternion.identity;
        }
    }

    // Map vertical aim input to both depth and height of the hand goal.
    public void MoveHand(Vector2 direction)
    {
        if(!handOut) return;

        handDirection.x = direction.x;
        handDirection.y = direction.y * forwardMovMultiplier;
        handDirection.z = direction.y * forwardMovMultiplier;
    }

    private void BellCollision()
    {
        int randomIndex = UnityEngine.Random.Range(0, bellSounds.Length);
        audioSource.clip = bellSounds[randomIndex];
        audioSource.Play();

        // Publish the same collision as a gameplay event so other systems can react to the ring.
        OnBellRing?.Invoke();
    }

    #region Test
    //private PlayerControls playerControls;
    
    //void Awake()
    //{
    //    playerControls = new PlayerControls();
    //}

    //void Update()
    //{
    //    if(playerControls.Gameplay.BellOut.WasPressedThisFrame())
    //    {
    //        PutHandOut();
    //    }
    //    else if(playerControls.Gameplay.BellOut.WasReleasedThisFrame())
    //    {
    //        PutHandIn();
    //    }
    //}

    //void OnEnable()
    //{
    //    playerControls.Enable();
    //}

    //void OnDisable()
    //{
    //    playerControls.Disable();
    //}
    #endregion
}
