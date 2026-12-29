using System.Collections.Generic;
using UnityEngine;

public enum PlayerStates
{
    Idle,
    Walking,
    Running,
    Jump,
    Fall,
    CrouchIdle,
    CrouchWalk,
    BellIdle
}

/// <summary>Builds the player state machine and connects input, locomotion, animation, audio and the bell.</summary>
[RequireComponent(typeof(CharacterFloorMovement), typeof(CharacterJump), typeof(CharacterCrouch))]
public class PlayerFSM : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] CharacterAim characterAim;
    [SerializeField] Transform playerCamera;
    [SerializeField] GameObject bellCamera;
    [SerializeField] Animator animator;
    [SerializeField] BellManager bellManager;
    [SerializeField] PlayerSoundManager soundManager;
    [Header("State Settings")]
    [SerializeField] PlayerStates initialState = PlayerStates.Idle;
    [SerializeField] WalkSettings walkSettings;
    [SerializeField] RunSettings runSettings;
    [SerializeField] JumpSettings jumpSettings;
    [SerializeField] FallSettings fallSettings;
    [SerializeField] CrouchWalkSettings crouchWalkSettings;
    [SerializeField] BellIdleSettings bellIdleSettings;
    [Header("Variables")]
    [SerializeField] float fallTime = 1.5f;

    // Components the states work with
    public PlayerControls Controls { get; private set; }
    public CharacterFloorMovement Movement { get; private set; }
    public CharacterGravitable Gravitable { get; private set; }
    public CharacterJump CharacterJump { get; private set; }
    public CharacterCrouch CharacterCrouch { get; private set; }
    public CharacterAim CharacterAim => characterAim;
    public Transform CameraPivot => playerCamera;
    public GameObject BellCamera => bellCamera;
    public Animator Animator => animator;
    public BellManager BellManager => bellManager;
    public PlayerSoundManager SoundManager => soundManager;

    private readonly StateMachine<PlayerFSM> machine = new StateMachine<PlayerFSM>();
    private readonly Dictionary<PlayerStates, State<PlayerFSM>> states = new Dictionary<PlayerStates, State<PlayerFSM>>();

    private CharacterController characterController;
    private FootIK footIK;
    private float fallTimer;


    void Awake()
    {
        characterController = GetComponent<CharacterController>();
        Movement = GetComponent<CharacterFloorMovement>();
        Gravitable = GetComponent<CharacterGravitable>();
        CharacterJump = GetComponent<CharacterJump>();
        CharacterCrouch = GetComponent<CharacterCrouch>();
        footIK = GetComponentInChildren<FootIK>();

        Controls = new PlayerControls();
    }

    void Start()
    {
        CreateStates();
        ChangeState(initialState);
    }

    void OnEnable()
    {
        Controls.Enable();
    }

    void OnDisable()
    {
        Controls.Disable();
    }

    void Update()
    {
        // The bell can be taken out from any state. BellIdle takes over the hand movement.
        if (Controls.Gameplay.BellOut.WasPressedThisFrame())
            bellManager.PutHandOut();
        else if (Controls.Gameplay.BellOut.WasReleasedThisFrame())
            bellManager.PutHandIn();

        machine.Update();

        animator.SetFloat("Vel", Movement.ActualVelocity.magnitude);

        if (footIK != null)
            footIK.Weight = Gravitable.IsGrounded ? 1f : 0f;

        CheckFall();
    }

    public void ChangeState(PlayerStates state)
    {
        machine.ChangeState(states[state]);
    }

    public void UpdateAim()
    {
        characterAim.SetAimInput(Controls.Gameplay.Aim.ReadValue<Vector2>());
    }

    private void CreateStates()
    {
        states[PlayerStates.Idle] = new PlayerIdle(this, machine);
        states[PlayerStates.Walking] = new PlayerWalk(this, machine, walkSettings);
        states[PlayerStates.Running] = new PlayerRun(this, machine, runSettings);
        states[PlayerStates.Jump] = new PlayerJump(this, machine, jumpSettings);
        states[PlayerStates.Fall] = new PlayerFall(this, machine, fallSettings);
        states[PlayerStates.CrouchIdle] = new CrouchIdle(this, machine);
        states[PlayerStates.CrouchWalk] = new CrouchWalk(this, machine, crouchWalkSettings);
        states[PlayerStates.BellIdle] = new BellIdle(this, machine, bellIdleSettings);
    }

    private void CheckFall()
    {
        if (Gravitable.IsGrounded || machine.CurrentState == states[PlayerStates.Fall])
        {
            fallTimer = 0f;
            return;
        }

        // Some time off the ground is required so small bumps don't trigger the fall
        fallTimer += Time.deltaTime;

        if (fallTimer >= fallTime && characterController.velocity.y < 0f)
            ChangeState(PlayerStates.Fall);
    }
}
