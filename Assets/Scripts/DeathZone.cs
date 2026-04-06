using UnityEngine;

/// DeathZone. Place a trigger collider below the level.
/// When the player falls into it, GameManager is notified.
/// Also plays a death sound.
public class DeathZone : MonoBehaviour
{
    [Header("Audio")]
    public AudioClip deathSound;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if (deathSound != null)
            AudioSource.PlayClipAtPoint(deathSound, other.transform.position);

        GameManager.Instance.PlayerDied();
    }
}
