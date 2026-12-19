using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Allows placement under a parent in the scene or prefab, then detaches the object while preserving its world pose.
/// </summary>
public class UnparentAtAwake : MonoBehaviour
{
    void Awake()
    {
        transform.parent = null;
    }
}
