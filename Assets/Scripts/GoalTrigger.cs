using UnityEngine;

/// <summary>
/// Goal trigger. When the player enters it, the level is completed.
/// Notifies GameManager which freezes the player and shows the complete panel.
/// </summary>
public class GoalTrigger : MonoBehaviour
{
    [Header("Audio")]
    public AudioClip goalSound;

    private bool triggered = false; // prevents firing more than once

    void OnTriggerEnter2D(Collider2D other)
    {
        if (triggered) return;
        if (!other.CompareTag("Player")) return;

        triggered = true;

        if (goalSound != null)
            AudioSource.PlayClipAtPoint(goalSound, transform.position);

        GameManager.Instance.CompleteLevel();
    }
}
