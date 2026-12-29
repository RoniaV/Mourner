using UnityEngine;

/// <summary>Moves a hand (and optionally the elbow) of a humanoid character towards a target, blending the IK weight smoothly.</summary>
[RequireComponent(typeof(Animator))]
public class HandIK : MonoBehaviour
{
    public enum HandSide
    {
        Left,
        Right
    }

    public float Weight { get; private set; }

    [SerializeField] HandSide hand = HandSide.Right;
    [SerializeField] Transform target;
    [Tooltip("Optional. The elbow bends towards this point.")]
    [SerializeField] Transform elbowHint;
    [Tooltip("Seconds the weight takes to go from 0 to 1 (or from 1 to 0).")]
    [SerializeField] float blendTime = 1f;

    private Animator animator;
    private float weightGoal;


    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        // Constant rate, so a full change takes exactly blendTime
        Weight = blendTime > 0f
            ? Mathf.MoveTowards(Weight, weightGoal, Time.deltaTime / blendTime)
            : weightGoal;
    }

    void OnAnimatorIK(int layerIndex)
    {
        if (target == null || Weight <= 0f)
            return;

        AvatarIKGoal goal = hand == HandSide.Left ? AvatarIKGoal.LeftHand : AvatarIKGoal.RightHand;

        animator.SetIKPosition(goal, target.position);
        animator.SetIKRotation(goal, target.rotation);
        animator.SetIKPositionWeight(goal, Weight);
        animator.SetIKRotationWeight(goal, Weight);

        if (elbowHint == null)
            return;

        AvatarIKHint hint = hand == HandSide.Left ? AvatarIKHint.LeftElbow : AvatarIKHint.RightElbow;

        animator.SetIKHintPosition(hint, elbowHint.position);
        animator.SetIKHintPositionWeight(hint, Weight);
    }

    /// <summary>Sets the weight the hand blends to: 1 reaches the target, 0 returns to the animation.</summary>
    public void SetWeightGoal(float goal)
    {
        weightGoal = Mathf.Clamp01(goal);
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }
}
