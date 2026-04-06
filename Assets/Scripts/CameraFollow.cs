using UnityEngine;

/// Keeps the camera within optional level bounds.
public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    public Transform target;

    [Header("Smoothing")]
    [Tooltip("Lower = snappier. 0.1–0.2 feels good for a platformer.")]
    public float smoothTime = 0.15f;

    [Header("Offset")]
    public Vector3 offset = new Vector3(0f, 1.5f, -10f);

    [Header("Level Bounds (optional — set 0,0 to disable)")]
    public Vector2 minBounds = Vector2.zero;
    public Vector2 maxBounds = Vector2.zero;
    private bool useBounds = false;

    private Vector3 velocity = Vector3.zero;

    void Start()
    {
        useBounds = (minBounds != Vector2.zero || maxBounds != Vector2.zero);
    }

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPos = target.position + offset;

        // Clamp to bounds if enabled
        if (useBounds)
        {
            desiredPos.x = Mathf.Clamp(desiredPos.x, minBounds.x, maxBounds.x);
            desiredPos.y = Mathf.Clamp(desiredPos.y, minBounds.y, maxBounds.y);
        }

        transform.position = Vector3.SmoothDamp(transform.position, desiredPos, ref velocity, smoothTime);
    }
}
