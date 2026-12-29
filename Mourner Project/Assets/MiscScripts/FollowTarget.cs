using UnityEngine;

/// <summary>Makes the object follow a target with an optional offset, instantly or smoothly.</summary>
public class FollowTarget : MonoBehaviour
{
    [SerializeField] Transform target;
    [SerializeField] Vector3 offset = Vector3.zero;
    [Tooltip("If enabled, the offset is applied in the target's local space.")]
    [SerializeField] bool localOffset = true;
    [SerializeField] bool followRotation = false;
    [Tooltip("Takes the rotation from the root of the target instead of the target itself.")]
    [SerializeField] bool useRootRotation = false;
    [Tooltip("Approximate smoothing time. 0 follows the target instantly.")]
    [SerializeField] float smoothTime = 0f;

    private Vector3 velocity;


    void LateUpdate()
    {
        Vector3 desiredPosition = localOffset ? target.TransformPoint(offset) : target.position + offset;

        transform.position = smoothTime > 0f
            ? Vector3.SmoothDamp(transform.position, desiredPosition, ref velocity, smoothTime)
            : desiredPosition;

        if (followRotation)
            transform.rotation = useRootRotation ? target.root.rotation : target.rotation;
    }
}
