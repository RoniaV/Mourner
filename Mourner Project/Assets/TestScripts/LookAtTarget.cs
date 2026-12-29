using UnityEngine;

/// <summary>Keeps the object looking at a target.</summary>
public class LookAtTarget : MonoBehaviour
{
    [SerializeField] Transform target;

    void Update()
    {
        transform.LookAt(target);
    }
}
