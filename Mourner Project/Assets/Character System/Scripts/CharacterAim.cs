using UnityEngine;

/// <summary>Rotates the body (yaw) and head (pitch) from an aim input, clamping the head pitch.</summary>
public class CharacterAim : MonoBehaviour
{
    [SerializeField] protected Transform head;
    [SerializeField] protected Transform body;
    [Header("Rotation Settings")]
    [SerializeField] protected float maxHeadAngle = 90f;
    [Tooltip("Degrees rotated per unit of aim input")]
    [SerializeField] float sensitivity = 0.1f;
    [Tooltip("Enable for rate inputs (gamepad stick). Leave disabled for mouse delta, which is already relative to the frame.")]
    [SerializeField] bool scaleByDeltaTime;
    [SerializeField] bool flipY;

    protected Vector2 aim;


    protected virtual void Update()
    {
        float scale = scaleByDeltaTime ? sensitivity * Time.deltaTime : sensitivity;

        body.Rotate(0f, aim.x * scale, 0f, Space.Self);
        head.Rotate(aim.y * scale, 0f, 0f, Space.Self);

        ClampHeadRotation();
    }

    public void SetAimInput(Vector2 direction)
    {
        aim = direction;

        aim.y = flipY ? -aim.y : aim.y;
    }

    private void ClampHeadRotation()
    {
        float pitch = ClampAngle(head.localEulerAngles.x, -maxHeadAngle, maxHeadAngle);
        head.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    // Clamps an euler angle (0-360) to the [min, max] range around 0
    private float ClampAngle(float angle, float min, float max)
    {
        if (angle > 180f)
            return Mathf.Max(angle, 360f + min);

        return Mathf.Min(angle, max);
    }
}
