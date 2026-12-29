using UnityEngine;

/// <summary>Makes the object follow a target with an optional offset, after the target has been updated.</summary>
public class FollowTarget : MonoBehaviour
{
    [SerializeField] Transform target;
    [SerializeField] Vector3 offset = Vector3.zero;
    [SerializeField] bool localOffset = true;
    [SerializeField] bool setRotation = false;

    void LateUpdate()
    {
        // A local offset follows the target rotation and scale. The world offset is added directly.
        Vector3 followPos = localOffset ? target.TransformPoint(offset) : target.position + offset;
        transform.position = followPos;

        // Optional rotation follows the root of the target hierarchy.
        if (setRotation)
            transform.rotation = target.root.rotation;
    }
}
