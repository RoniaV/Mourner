using System;
using System.Collections;
using UnityEngine;

/// <summary>Applies a jump impulse to the gravitable character when grounded, with an optional cooldown.</summary>
[RequireComponent(typeof(CharacterGravitable))]
public class CharacterJump : MonoBehaviour
{
    public event Action OnJump;

    public bool IsJumping { get; private set; }

    [Tooltip("Height reached by the jump")]
    [SerializeField] float jumpHeight = 4f;
    [Tooltip("Seconds after landing before the next jump")]
    [SerializeField] float jumpCooldown;

    private CharacterGravitable characterGravitable;
    private bool canJump = true;

    protected bool doJump;


    protected virtual void Awake()
    {
        characterGravitable = GetComponent<CharacterGravitable>();
    }

    void OnEnable()
    {
        characterGravitable.OnLanded += Land;
    }

    void OnDisable()
    {
        characterGravitable.OnLanded -= Land;
    }

    void FixedUpdate()
    {
        if (!doJump)
            return;

        doJump = false;

        if (!characterGravitable.IsGrounded)
            return;

        IsJumping = true;
        canJump = false;
        characterGravitable.AddVerticalVelocity(Mathf.Sqrt(2f * jumpHeight * Mathf.Abs(characterGravitable.Gravity)));
        OnJump?.Invoke();
    }

    /// <summary>Requests a jump for the next physics step. Returns false if the character can't jump now.</summary>
    public bool Jump()
    {
        if (!canJump || !characterGravitable.IsGrounded)
            return false;

        doJump = true;
        return true;
    }

    private void Land()
    {
        if (!IsJumping)
            return;

        IsJumping = false;

        if (jumpCooldown > 0f)
            StartCoroutine(JumpCooldown());
        else
            canJump = true;
    }

    private IEnumerator JumpCooldown()
    {
        yield return new WaitForSeconds(jumpCooldown);
        canJump = true;
    }
}
