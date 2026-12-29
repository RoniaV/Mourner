using UnityEngine;

/// <summary>Sets the center (this object) and the radius of the circle used by the RadiusClip shader.</summary>
[ExecuteAlways]
public class RadiusClipController : MonoBehaviour
{
    [SerializeField] float radius = 3f;
    [Tooltip("Width of the dissolving edge inside the circle. 0 gives a hard cut.")]
    [SerializeField] float softness;

    private const string CenterProperty = "_RadiusClipCenter";
    private const string RadiusProperty = "_RadiusClipRadius";
    private const string SoftnessProperty = "_RadiusClipSoftness";
    private const string EnabledProperty = "_RadiusClipEnabled";


    void OnEnable()
    {
        Shader.SetGlobalFloat(EnabledProperty, 1f);
        Shader.SetGlobalFloat(RadiusProperty, radius);
        Shader.SetGlobalFloat(SoftnessProperty, softness);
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
        // Keeps the shader updated while the values are edited in the inspector
        Shader.SetGlobalFloat(RadiusProperty, radius);
        Shader.SetGlobalFloat(SoftnessProperty, softness);
    }

    public void SetRadius(float newRadius)
    {
        radius = newRadius;
        Shader.SetGlobalFloat(RadiusProperty, radius);
    }

    public void SetSoftness(float newSoftness)
    {
        softness = newSoftness;
        Shader.SetGlobalFloat(SoftnessProperty, softness);
    }

    void OnDrawGizmosSelected()
    {
        if (!isActiveAndEnabled)
            return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}
