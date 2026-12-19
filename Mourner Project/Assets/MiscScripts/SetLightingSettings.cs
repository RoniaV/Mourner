using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Applies a dark ambient sky color and disables the assigned directional light when the scene starts.
/// </summary>
public class SetLightingSettings : MonoBehaviour
{
    [SerializeField] GameObject groundDirectionalLight;

    void Awake()
    {
        groundDirectionalLight.SetActive(false);
        RenderSettings.ambientSkyColor = Color.black;
    }
}
