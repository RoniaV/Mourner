using UnityEngine;

/// <summary>Makes the head of a humanoid character look at a target. The effect fades out when the target is behind the body.</summary>
[RequireComponent(typeof(Animator))]
public class HeadLookAtIK : MonoBehaviour
{
    [Tooltip("What the character looks at. For a first person camera, use an empty object placed in front of it.")]
    [SerializeField] Transform target;
    [Tooltip("Reference for the facing direction of the body. If empty, this object is used.")]
    [SerializeField] Transform body;
    [Header("Weights")]
    [SerializeField, Range(0f, 1f)] float bodyWeight = 0f;
    [SerializeField, Range(0f, 1f)] float headWeight = 1f;
    [SerializeField, Range(0f, 1f)] float eyesWeight = 0f;
    [Tooltip("0 allows any rotation, 1 keeps the head from turning away from the body.")]
    [SerializeField, Range(0f, 1f)] float clampWeight = 0.5f;
    [Header("Fade by angle")]
    [SerializeField] float weightMultiplier = 1f;
    [Tooltip("Higher values keep the head looking at the target when it is further to the side.")]
    [SerializeField] float weightOffset = 0.2f;
    [Tooltip("Seconds the weight takes to go from 0 to 1 (or from 1 to 0).")]
    [SerializeField] float blendTime = 0.3f;

    private Animator animator;
    private float currentWeight;


    void Awake()
    {
        animator = GetComponent<Animator>();

        if (body == null)
            body = transform;
    }

    void OnAnimatorIK(int layerIndex)
    {
        // The weight blend runs once per frame, so only the base layer is processed
        if (layerIndex != 0)
            return;

        Transform head = animator.GetBoneTransform(HumanBodyBones.Head);
        float targetWeight = 0f;

        if (target != null && head != null)
        {
            Vector3 directionToTarget = (target.position - head.position).normalized;
            float dot = Vector3.Dot(body.forward, directionToTarget);

            targetWeight = Mathf.Clamp01((dot + weightOffset) * weightMultiplier);
            animator.SetLookAtPosition(target.position);
        }

        // Constant rate, so a full change takes exactly blendTime
        currentWeight = blendTime > 0f
            ? Mathf.MoveTowards(currentWeight, targetWeight, Time.deltaTime / blendTime)
            : targetWeight;
        animator.SetLookAtWeight(currentWeight, bodyWeight, headWeight, eyesWeight, clampWeight);
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }
}
