using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Follows an assigned point in LateUpdate so it uses the target pose after normal Update callbacks.
/// </summary>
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
