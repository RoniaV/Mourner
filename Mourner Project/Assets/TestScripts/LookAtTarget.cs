using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Points a scene test object at the assigned world-space target every frame.
/// </summary>
public class LookAtTarget : MonoBehaviour
{
    [SerializeField] Transform target;

    void Update()
    {
        transform.LookAt(target);
    }
}
