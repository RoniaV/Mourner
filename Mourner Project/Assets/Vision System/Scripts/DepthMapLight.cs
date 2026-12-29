using System.Collections.Generic;
using UnityEngine;

/// <summary>Makes a light show its color over the depth map, both on the surfaces it reaches and as a glow in the air.</summary>
[RequireComponent(typeof(Light))]
public class DepthMapLight : MonoBehaviour
{
    [Tooltip("Color on the surfaces within the light range")]
    [SerializeField] float surfaceStrength = 1f;
    [Tooltip("Glow around the light, visible even with nothing to light")]
    [SerializeField] float glowStrength = 0.6f;
    [Tooltip("Size of the effect relative to the light range")]
    [SerializeField] float rangeMultiplier = 1.5f;

    private const int MaxLights = 16;
    private static readonly List<DepthMapLight> activeLights = new List<DepthMapLight>();
    private static readonly Vector4[] positions = new Vector4[MaxLights];
    private static readonly Vector4[] colors = new Vector4[MaxLights];
    private static readonly float[] glows = new float[MaxLights];

    private Light source;


    void OnEnable()
    {
        source = GetComponent<Light>();
        activeLights.Add(this);
    }

    void LateUpdate()
    {
        // One of them sends the data of all the lights to the DepthMap shader
        if (activeLights[0] == this)
            Upload();
    }

    void OnDisable()
    {
        activeLights.Remove(this);
        Upload();
    }

    private static void Upload()
    {
        int count = 0;

        foreach (DepthMapLight depthLight in activeLights)
        {
            Light light = depthLight.source;

            if (count == MaxLights || !light.enabled || light.intensity <= 0f)
                continue;

            Vector3 position = light.transform.position;
            Color color = light.color;

            positions[count] = new Vector4(position.x, position.y, position.z, light.range * depthLight.rangeMultiplier);
            colors[count] = new Vector4(color.r, color.g, color.b, light.intensity * depthLight.surfaceStrength);
            glows[count] = Mathf.Clamp01(light.intensity) * depthLight.glowStrength;
            count++;
        }

        Shader.SetGlobalVectorArray("_DepthLightPositions", positions);
        Shader.SetGlobalVectorArray("_DepthLightColors", colors);
        Shader.SetGlobalFloatArray("_DepthLightGlows", glows);
        Shader.SetGlobalFloat("_DepthLightCount", count);
    }
}
