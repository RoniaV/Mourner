using UnityEngine;

/// <summary>Detaches the object from its parent on Awake, keeping its world position.</summary>
public class UnparentAtAwake : MonoBehaviour
{
    void Awake()
    {
        transform.parent = null;
    }
}
