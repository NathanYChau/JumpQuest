using UnityEngine;
using UnityEngine.SceneManagement;

/// Handles main menu button interactions.
/// Attach this to a GameObject in the MainMenu scene.
/// Wire UI buttons in the Inspector.
public class MainMenu : MonoBehaviour
{
    [Tooltip("Name of the first gameplay scene")]
    public string firstLevelScene = "Level1";

    /// Called by the Play button
    public void PlayGame()
    {
        SceneManager.LoadScene(firstLevelScene);
    }

    /// Called by the Quit button
    public void QuitGame()
    {
        Application.Quit();
        // In the Editor, stop play mode
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
