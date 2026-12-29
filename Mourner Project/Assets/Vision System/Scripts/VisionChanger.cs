using System;
using UnityEngine;

/// <summary>Grows the vision while the bell is active. The clipped geometry, the color area and the light share one radius.</summary>
public class VisionChanger : MonoBehaviour
{
    public static event Action OnTurnOn;
    public static event Action OnTurnOff;

    public bool On { get; private set; }

    [SerializeField] RadiusClipController radiusClip;
    [Tooltip("Light that grows with the vision. If empty, the player light is used.")]
    [SerializeField] Light visionLight;
    [Header("Radius")]
    [Tooltip("Radius around the girl without the bell")]
    [SerializeField] float lightOffRadius = 1.5f;
    [Tooltip("Radius while the bell is active")]
    [SerializeField] float lightOnRadius = 3.5f;
    [Header("Soft edges (meters)")]
    [Tooltip("The clipped geometry fades inwards, up to the radius")]
    [SerializeField] float clipEdgeSoftness = 1f;
    [Tooltip("The color fades inwards, up to the radius")]
    [SerializeField] float colorEdgeSoftness = 1.5f;
    [Header("Transition")]
    [SerializeField] float growDuration = 1.5f;
    [SerializeField] float shrinkDuration = 0.8f;
    [SerializeField] AnimationCurve easing = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
    [Header("Depth map, distances from the girl")]
    [SerializeField] float idleWhiteDistance = 1f;
    [SerializeField] float idleBlackDistance = 7f;
    [SerializeField] float bellWhiteDistance = 2f;
    [SerializeField] float bellBlackDistance = 8f;
    [Header("Color inside the radius (0 = black and white)")]
    [SerializeField, Range(0f, 1f)] float idleSaturation = 0f;
    [SerializeField, Range(0f, 1f)] float bellSaturation = 1f;
    [Header("Light")]
    [SerializeField] float idleLightIntensity = 3f;
    [SerializeField] float bellLightIntensity = 1f;
    [Tooltip("The light range is the radius multiplied by this value, as a point light fades out before its range")]
    [SerializeField] float lightRangeMultiplier = 2f;

    private const string SaturationProperty = "_VisionSaturation";
    private const string ColorSoftnessProperty = "_VisionColorSoftness";
    private const string WhiteDistanceProperty = "_DepthWhiteDistance";
    private const string BlackDistanceProperty = "_DepthBlackDistance";

    private Transform bell;
    private Vector3 lightLocalPosition;
    private float blend; // 0 = idle, 1 = bell


    void OnEnable()
    {
        BellManager.OnBellRing += TurnOn;
        BellManager.OnHandIn += TurnOff;
    }

    void Start()
    {
        if (visionLight == null)
            visionLight = radiusClip.transform.parent.GetComponentInChildren<Light>();

        lightLocalPosition = visionLight.transform.localPosition;

        BellManager bellManager = FindObjectOfType<BellManager>();

        if (bellManager != null)
            bell = bellManager.Bell;
    }

    void LateUpdate()
    {
        float duration = On ? growDuration : shrinkDuration;
        float target = On ? 1f : 0f;
        blend = duration > 0f ? Mathf.MoveTowards(blend, target, Time.deltaTime / duration) : target;

        Apply(easing.Evaluate(blend));
    }

    void OnDisable()
    {
        BellManager.OnBellRing -= TurnOn;
        BellManager.OnHandIn -= TurnOff;
    }

    private void TurnOn()
    {
        if (On)
            return;

        On = true;
        OnTurnOn?.Invoke();
    }

    private void TurnOff()
    {
        if (!On)
            return;

        On = false;
        OnTurnOff?.Invoke();
    }

    private void Apply(float amount)
    {
        float radius = Mathf.Lerp(lightOffRadius, lightOnRadius, amount);

        radiusClip.SetRadius(radius);
        radiusClip.SetSoftness(clipEdgeSoftness);
        Shader.SetGlobalFloat(ColorSoftnessProperty, colorEdgeSoftness);
        Shader.SetGlobalFloat(WhiteDistanceProperty, Mathf.Lerp(idleWhiteDistance, bellWhiteDistance, amount));
        Shader.SetGlobalFloat(BlackDistanceProperty, Mathf.Lerp(idleBlackDistance, bellBlackDistance, amount));
        Shader.SetGlobalFloat(SaturationProperty, Mathf.Lerp(idleSaturation, bellSaturation, amount));

        visionLight.range = radius * lightRangeMultiplier;
        visionLight.intensity = Mathf.Lerp(idleLightIntensity, bellLightIntensity, amount);

        // The light moves to the bell as the vision grows
        if (bell != null)
        {
            Vector3 restPosition = visionLight.transform.parent.TransformPoint(lightLocalPosition);
            visionLight.transform.position = Vector3.Lerp(restPosition, bell.position, amount);
        }
    }
}
