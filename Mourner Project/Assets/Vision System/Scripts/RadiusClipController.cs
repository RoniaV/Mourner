using UnityEngine;

/// <summary>Sets the center (this object) and the radius of the circle used by the RadiusClip shader.</summary>
[ExecuteAlways]
public class RadiusClipController : MonoBehaviour
{
    [SerializeField] float radius = 3f;

    private const string CenterProperty = "_RadiusClipCenter";
    private const string RadiusProperty = "_RadiusClipRadius";
    private const string EnabledProperty = "_RadiusClipEnabled";


    void OnEnable()
    {
        Shader.SetGlobalFloat(EnabledProperty, 1f);
        Shader.SetGlobalFloat(RadiusProperty, radius);
    }

    void Update()
    {
        Shader.SetGlobalVector(CenterProperty, transform.position);
    }

    void OnDisable()
    {
        Shader.SetGlobalFloat(EnabledProperty, 0f);
    }

    void OnValidate()
    {
        // Keeps the shader updated while the radius is edited in the inspector
        Shader.SetGlobalFloat(RadiusProperty, radius);
    }

    public void SetRadius(float newRadius)
    {
        radius = newRadius;
        Shader.SetGlobalFloat(RadiusProperty, radius);
    }

    void OnDrawGizmosSelected()
    {
        if (!isActiveAndEnabled)
            return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}
