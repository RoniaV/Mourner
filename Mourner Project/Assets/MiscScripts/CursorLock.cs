using UnityEngine;

/// <summary>Locks (or confines) and hides the cursor while enabled, and restores it when disabled. Typical for first person games.</summary>
public class CursorLock : MonoBehaviour
{
    [SerializeField] CursorLockMode lockMode = CursorLockMode.Locked;
    [SerializeField] bool hideCursor = true;


    void OnEnable()
    {
        Cursor.lockState = lockMode;
        Cursor.visible = !hideCursor;
    }

    void OnDisable()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
