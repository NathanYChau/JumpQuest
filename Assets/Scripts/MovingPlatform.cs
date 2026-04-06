using UnityEngine;

/// MovingPlatform. Moves back and forth between two points.
/// The player is automatically parented to the platform while standing on it,
/// so they ride it without slipping.
public class MovingPlatform : MonoBehaviour
{
    [Header("Movement")]
    [Tooltip("Local offset for point B relative to starting position")]
    public Vector2 moveOffset = new Vector2(4f, 0f);

    [Tooltip("Speed in units per second")]
    public float speed = 3f;

    // Computed world-space waypoints
    private Vector3 pointA;
    private Vector3 pointB;
    private Vector3 target;

    void Start()
    {
        pointA = transform.position;
        pointB = transform.position + (Vector3)moveOffset;
        target = pointB;
    }

    void Update()
    {
        // Move toward current target
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);

        // Flip target when we arrive
        if (Vector3.Distance(transform.position, target) < 0.05f)
            target = (target == pointA) ? pointB : pointA;
    }

    // ── Player Riding ─────────────────────────────────────────────────────

    /// <summary>Parent the player to this platform so they ride it.</summary>
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
            collision.transform.SetParent(transform);
    }

    /// <summary>Un-parent the player when they leave the platform.</summary>
    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
            collision.transform.SetParent(null);
    }

    // ── Gizmos ────────────────────────────────────────────────────────────

    void OnDrawGizmosSelected()
    {
        Vector3 a = Application.isPlaying ? pointA : transform.position;
        Vector3 b = Application.isPlaying ? pointB : transform.position + (Vector3)moveOffset;
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(a, b);
        Gizmos.DrawSphere(a, 0.15f);
        Gizmos.DrawSphere(b, 0.15f);
    }
}
