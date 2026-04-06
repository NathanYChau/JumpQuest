using UnityEngine;

/// Star collectible. Calls GameManager.StarCollected() when the player touches it.
public class Star : MonoBehaviour
{
    public float bobAmplitude = 0.15f;
    public float bobSpeed = 2f;

    [Header("Audio")]
    public AudioClip collectSound;

    private Vector3 startPosition;

    void Start() { startPosition = transform.position; }

    void Update()
    {
        // bob up and down
        float newY = startPosition.y + Mathf.Sin(Time.time * bobSpeed * Mathf.PI * 2f) * bobAmplitude;
        transform.position = new Vector3(startPosition.x, newY, startPosition.z);
        transform.Rotate(0f, 0f, 90f * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        if (collectSound != null)
            AudioSource.PlayClipAtPoint(collectSound, transform.position, 0.8f);
        GameManager.Instance.StarCollected();
        Destroy(gameObject);
    }
}
