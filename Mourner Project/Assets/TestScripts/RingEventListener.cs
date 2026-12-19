using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Logs a message when the bell event fires to verify the scene wiring without a visual response.
/// </summary>
public class RingEventListener : MonoBehaviour
{
    void OnEnable()
    {
        BellManager.OnBellRing += ListenRing;
    }

    void OnDisable()
    {
        BellManager.OnBellRing -= ListenRing;
    }

    private void ListenRing()
    {
        Debug.Log("OwO I heard it!");
    }
}
