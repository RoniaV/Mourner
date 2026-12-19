using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Publishes the reveal center, radius and toggle as shader globals for materials using the vision effect.
/// </summary>
[ExecuteAlways]
public class SetClipSpace : MonoBehaviour
{
    [SerializeField] float radius = 3;

    private bool on = false;

    // All consumers share the same globals. Multiple active publishers can overwrite each other.
    void OnEnable()
    {
        on = true;
        Shader.SetGlobalFloat("_toggle", 1);
    }

    void Start()
    {
        Shader.SetGlobalFloat("_radius", radius);
    }

    void OnDisable()
    {
        on = false;
        Shader.SetGlobalFloat("_toggle", 0);
    }

    void Update()
    {
        Shader.SetGlobalVector("_worldCenter", (Vector4)transform.position);

#if UNITY_EDITOR
        Shader.SetGlobalFloat("_radius", radius);
#endif
    }

    // Apply bell-driven radius changes immediately, including in player builds.
    public void SetRadius(float radius)
    {
        this.radius = radius;
        Shader.SetGlobalFloat("_radius", radius);
    }

    void OnDrawGizmosSelected()
    {
        if (on)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, radius);
        }
    }
}
