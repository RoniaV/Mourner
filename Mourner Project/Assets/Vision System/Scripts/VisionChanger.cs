using System;
using UnityEngine;

/// <summary>Widens the vision when the bell rings and narrows it when the hand is put away.</summary>
public class VisionChanger : MonoBehaviour
{
    public static event Action OnTurnOn;
    public static event Action OnTurnOff;

    public bool On { get; private set; }

    [SerializeField] Animator lightAnimator;
    [Header("Vision Settings")]
    [SerializeField] RadiusClipController radiusClip;
    [SerializeField] float lightOnRadius = 3.5f;
    [SerializeField] float lightOffRadius = 1.5f;


    void OnEnable()
    {
        BellManager.OnBellRing += TurnOn;
        BellManager.OnHandIn += TurnOff;
    }

    void Start()
    {
        ApplyVision(false);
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

        ApplyVision(true);
        OnTurnOn?.Invoke();
    }

    private void TurnOff()
    {
        if (!On)
            return;

        ApplyVision(false);
        OnTurnOff?.Invoke();
    }

    private void ApplyVision(bool on)
    {
        On = on;
        lightAnimator.SetBool("Ring", on);
        radiusClip.SetRadius(on ? lightOnRadius : lightOffRadius);
    }
}
