using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Locks and hides the cursor when the test scene starts so mouse deltas can drive the camera.
/// </summary>
public class CenterMouse : MonoBehaviour
{
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
