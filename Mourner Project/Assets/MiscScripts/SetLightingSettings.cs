using UnityEngine;

/// <summary>Turns the scene dark when it starts.</summary>
public class SetLightingSettings : MonoBehaviour
{
    [SerializeField] GameObject groundDirectionalLight;

    void Awake()
    {
        groundDirectionalLight.SetActive(false);
        RenderSettings.ambientSkyColor = Color.black;
    }
}
