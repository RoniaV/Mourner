using System.Collections.Generic;
using UnityEngine;

/// <summary>Vision area around an object, opened by ringing the bell near it. It looks like the area of the girl:
/// color inside the radius and a depth map around it.</summary>
public class VisionBubble : MonoBehaviour
{
    [Header("Activation")]
    [Tooltip("How close the bell has to ring to open the area")]
    [SerializeField] float activationDistance = 4f;
    [Tooltip("Seconds the area stays open. 0 keeps it open forever.")]
    [SerializeField] float duration;
    [Header("Radius (closed -> open)")]
    [SerializeField] float closedRadius = 0f;
    [Tooltip("Radius when the area is open")]
    [SerializeField] float radius = 3f;
    [Header("Depth map, distances from the object")]
    [SerializeField] float closedWhiteDistance = 0f;
    [SerializeField] float closedBlackDistance = 0f;
    [SerializeField] float openWhiteDistance = 2f;
    [SerializeField] float openBlackDistance = 8f;
    [Header("Color inside the radius (0 = black and white)")]
    [SerializeField, Range(0f, 1f)] float closedSaturation = 0f;
    [SerializeField, Range(0f, 1f)] float openSaturation = 1f;
    [Header("Transition")]
    [SerializeField] float growDuration = 1.5f;
    [SerializeField] float shrinkDuration = 1.5f;
    [SerializeField] AnimationCurve easing = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
    [Header("Light (optional)")]
    [SerializeField] Light visionLight;
    [SerializeField] float closedLightIntensity = 0f;
    [SerializeField] float openLightIntensity = 1f;
    [SerializeField] float lightRangeMultiplier = 2f;

    // Size of the shader arrays. Only the visible areas are sent and checked
    private const int MaxBubbles = 32;
    private static readonly List<VisionBubble> bubbles = new List<VisionBubble>();
    private static readonly Vector4[] areas = new Vector4[MaxBubbles];
    private static readonly Vector4[] looks = new Vector4[MaxBubbles];

    private Transform bell;
    private bool open;
    private float timeLeft;
    private float blend; // 0 = closed, 1 = open

    private float Amount => easing.Evaluate(blend);


    void OnEnable()
    {
        bubbles.Add(this);
        BellManager.OnBellRing += CheckRing;
    }

    void Start()
    {
        BellManager bellManager = FindObjectOfType<BellManager>();

        if (bellManager != null)
            bell = bellManager.Bell;
    }

    void LateUpdate()
    {
        if (open && duration > 0f)
        {
            timeLeft -= Time.deltaTime;
            open = timeLeft > 0f;
        }

        float transition = open ? growDuration : shrinkDuration;
        float target = open ? 1f : 0f;
        blend = transition > 0f ? Mathf.MoveTowards(blend, target, Time.deltaTime / transition) : target;

        ApplyLight();

        // One of them sends the data of all the areas to the shaders
        if (bubbles[0] == this)
            Upload();
    }

    void OnDisable()
    {
        BellManager.OnBellRing -= CheckRing;
        bubbles.Remove(this);
        Upload();
    }

    private void CheckRing()
    {
        if (bell == null || Vector3.Distance(transform.position, bell.position) > activationDistance)
            return;

        open = true;
        timeLeft = duration;
    }

    private void ApplyLight()
    {
        if (visionLight == null)
            return;

        visionLight.range = Mathf.Lerp(closedRadius, radius, Amount) * lightRangeMultiplier;
        visionLight.intensity = Mathf.Lerp(closedLightIntensity, openLightIntensity, Amount);
    }

    private static void Upload()
    {
        int count = 0;

        foreach (VisionBubble bubble in bubbles)
        {
            float amount = bubble.Amount;
            float currentRadius = Mathf.Lerp(bubble.closedRadius, bubble.radius, amount);
            float black = Mathf.Lerp(bubble.closedBlackDistance, bubble.openBlackDistance, amount);

            if (count == MaxBubbles || (currentRadius <= 0f && black <= 0f))
                continue;

            Vector3 position = bubble.transform.position;
            float white = Mathf.Lerp(bubble.closedWhiteDistance, bubble.openWhiteDistance, amount);
            float saturation = Mathf.Lerp(bubble.closedSaturation, bubble.openSaturation, amount);

            areas[count] = new Vector4(position.x, position.y, position.z, currentRadius);
            looks[count] = new Vector4(white, black, saturation, 0f);
            count++;
        }

        Shader.SetGlobalVectorArray("_RadiusClipAreas", areas);
        Shader.SetGlobalVectorArray("_VisionAreaLooks", looks);
        Shader.SetGlobalFloat("_RadiusClipAreaCount", count);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, radius);
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, activationDistance);
    }
}
