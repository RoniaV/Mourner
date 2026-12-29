using UnityEngine;

/// <summary>Foot IK for humanoid characters: plants each foot on the ground and lowers the body on uneven terrain.</summary>
[RequireComponent(typeof(Animator))]
public class FootIK : MonoBehaviour
{
    public float Weight
    {
        get => weight;
        set => weight = Mathf.Clamp01(value);
    }

    [SerializeField] LayerMask groundLayers;
    [Tooltip("Global weight of the effect. Set it to 0 while the character is in the air.")]
    [SerializeField, Range(0f, 1f)] float weight = 1f;
    [Header("Feet")]
    [Tooltip("Distance from the foot bone to the sole. The foot is placed this high above the ground.")]
    [SerializeField, Range(0f, 1f)] float footHeight = 0.1f;
    [Tooltip("How far above and below the animated foot the ground is searched.")]
    [SerializeField] float maxStepHeight = 0.5f;
    [Tooltip("Maximum speed (units per second) at which a foot follows changes in the ground height, e.g. stairs.")]
    [SerializeField] float footSpeed = 3f;
    [Header("Body")]
    [SerializeField] bool adjustBody = true;
    [Tooltip("Approximate time the body takes to reach a new height. Higher values filter quick changes, e.g. stairs.")]
    [SerializeField] float bodySmoothTime = 0.3f;
    [Tooltip("The body ignores drops smaller than this.")]
    [SerializeField] float bodyDeadZone = 0f;

    private class Foot
    {
        public AvatarIKGoal goal;
        public string weightParameter;
        public bool hasWeightParameter;
        public bool hasGround;
        public float groundHeight;
        public float groundDelta;
        public Vector3 rayOrigin;
        public Vector3 targetPosition;

        public Foot(AvatarIKGoal goal)
        {
            this.goal = goal;
            weightParameter = $"IK{goal}Weight";
        }
    }

    private Animator animator;
    private Foot[] feet;
    private float bodyOffset;
    private float bodyOffsetVelocity;


    void Awake()
    {
        animator = GetComponent<Animator>();
        feet = new Foot[] { new Foot(AvatarIKGoal.LeftFoot), new Foot(AvatarIKGoal.RightFoot) };

        foreach (Foot foot in feet)
            foot.hasWeightParameter = HasFloatParameter(foot.weightParameter);
    }

    void OnAnimatorIK(int layerIndex)
    {
        // The IK Pass has to be enabled on the base layer. Other layers are ignored so the smoothing runs once per frame
        if (layerIndex != 0)
            return;

        foreach (Foot foot in feet)
            UpdateFoot(foot);

        if (adjustBody)
            UpdateBody();
    }

    private void UpdateFoot(Foot foot)
    {
        Vector3 animatedPosition = animator.GetIKPosition(foot.goal);

        // The ray starts above the foot in case the ground is higher than the animated foot
        foot.rayOrigin = animatedPosition + Vector3.up * maxStepHeight;
        bool hasGround = Physics.Raycast(foot.rayOrigin, Vector3.down, out RaycastHit hit, maxStepHeight * 2f, groundLayers);

        if (!hasGround)
        {
            foot.hasGround = false;
            animator.SetIKPositionWeight(foot.goal, 0f);
            animator.SetIKRotationWeight(foot.goal, 0f);
            return;
        }

        float targetHeight = hit.point.y + footHeight;

        // After losing the ground (e.g. a jump) the foot snaps to it instead of sliding from an old height
        if (!foot.hasGround)
            foot.groundHeight = targetHeight;

        foot.hasGround = true;
        foot.groundHeight = Mathf.MoveTowards(foot.groundHeight, targetHeight, footSpeed * Time.deltaTime);
        foot.groundDelta = hit.point.y - transform.position.y;

        // A foot on or below the ground is always planted. Otherwise the animation curve decides (e.g. foot in the air while walking)
        float animationWeight = foot.hasWeightParameter ? animator.GetFloat(foot.weightParameter) : 0f;
        float footWeight = (animatedPosition.y <= targetHeight ? 1f : animationWeight) * weight;

        foot.targetPosition = new Vector3(animatedPosition.x, foot.groundHeight, animatedPosition.z);
        Quaternion targetRotation = Quaternion.FromToRotation(Vector3.up, hit.normal) * transform.rotation;

        animator.SetIKPositionWeight(foot.goal, footWeight);
        animator.SetIKRotationWeight(foot.goal, footWeight);
        animator.SetIKPosition(foot.goal, foot.targetPosition);
        animator.SetIKRotation(foot.goal, targetRotation);
    }

    // The body goes down to the lowest ground under the feet. It assumes the origin of this object is at the character's feet
    private void UpdateBody()
    {
        float targetOffset = 0f;

        foreach (Foot foot in feet)
        {
            if (foot.hasGround)
                targetOffset = Mathf.Min(targetOffset, foot.groundDelta);
        }

        targetOffset = Mathf.Clamp(targetOffset + bodyDeadZone, -maxStepHeight, 0f);
        // SmoothDamp on purpose: it works as a filter, so brief height changes barely move the body
        bodyOffset = Mathf.SmoothDamp(bodyOffset, targetOffset, ref bodyOffsetVelocity, bodySmoothTime);

        animator.bodyPosition += Vector3.up * bodyOffset * weight;
    }

    private bool HasFloatParameter(string parameterName)
    {
        if (animator.runtimeAnimatorController == null)
            return false;

        foreach (AnimatorControllerParameter parameter in animator.parameters)
        {
            if (parameter.type == AnimatorControllerParameterType.Float && parameter.name == parameterName)
                return true;
        }

        return false;
    }

    void OnDrawGizmosSelected()
    {
        if (!Application.isPlaying || feet == null)
            return;

        foreach (Foot foot in feet)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(foot.rayOrigin, foot.rayOrigin + Vector3.down * maxStepHeight * 2f);

            if (!foot.hasGround)
                continue;

            Gizmos.color = Color.red;
            Gizmos.DrawSphere(foot.targetPosition, 0.04f);
        }
    }
}
