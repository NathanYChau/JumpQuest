using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

/// Singleton GameManager. Finds UI by name after every scene load.
/// Tracks which level the player is on and loads the next one on completion.
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    //  Stars 
    private int starsCollected = 0;
    private int totalStars = 0;

    //  Lives 
    [Header("Lives")]
    public int startingLives = 3;
    private int livesRemaining;

    //  Level Order 
    [Header("Level Order (fill in Scene names in order)")]
    public string[] levelScenes; //["SampleScene", "Level2"]
    private int currentLevelIndex = 0;

    //  UI 
    private TextMeshProUGUI starText;
    private TextMeshProUGUI livesText;
    private GameObject levelCompletePanel;
    private TextMeshProUGUI levelCompleteText;

    //  Internal 
    private bool levelComplete = false;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        livesRemaining = startingLives;
    }

    void Start()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        FindUIReferences();
        StartLevel();
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        levelComplete = false;
        FindUIReferences();
        StartLevel();
    }

    void FindUIReferences()
    {
        starText = FindTMP("StarText");
        livesText = FindTMP("LivesText");
        levelCompleteText = FindTMP("LevelCompleteText");

        GameObject panel = GameObject.Find("LevelCompletePanel");
        if (panel != null)
        {
            levelCompletePanel = panel;
            levelCompletePanel.SetActive(false);
        }
    }

    TextMeshProUGUI FindTMP(string objectName)
    {
        GameObject obj = GameObject.Find(objectName);
        if (obj != null) return obj.GetComponent<TextMeshProUGUI>();
        return null;
    }

    //  Level Flow 

    public void StartLevel()
    {
        starsCollected = 0;
        totalStars = FindObjectsByType<Star>(FindObjectsSortMode.None).Length;
        if (levelCompletePanel != null) levelCompletePanel.SetActive(false);
        UpdateStarUI();
        UpdateLivesUI();

        // Sync currentLevelIndex to whichever scene just loaded
        string currentScene = SceneManager.GetActiveScene().name;
        for (int i = 0; i < levelScenes.Length; i++)
        {
            if (levelScenes[i] == currentScene)
            {
                currentLevelIndex = i;
                break;
            }
        }
    }

    /// <summary>Called by GoalTrigger. Freezes player and shows complete panel.</summary>
    public void CompleteLevel()
    {
        if (levelComplete) return;
        levelComplete = true;

        // Freeze the player
        PlayerController player = FindFirstObjectByType<PlayerController>();
        if (player != null) player.enabled = false;

        // Determine if there is a next level
        bool hasNextLevel = currentLevelIndex + 1 < levelScenes.Length;
        string continuePrompt = hasNextLevel ? "Press Space for next level" : "Press Space to finish";

        if (levelCompletePanel != null)
        {
            levelCompletePanel.SetActive(true);
            if (levelCompleteText != null)
                levelCompleteText.text = $"Level Complete!\nStars: {starsCollected}/{totalStars}\n\n{continuePrompt}";
        }
    }

    /// <summary>Called when Space is pressed after level complete.</summary>
    public void ContinueAfterLevelComplete()
    {
        bool hasNextLevel = currentLevelIndex + 1 < levelScenes.Length;

        if (hasNextLevel)
        {
            currentLevelIndex++;
            SceneManager.LoadScene(levelScenes[currentLevelIndex]);
        }
        else
        {
            // All levels done — go back to main menu and reset
            currentLevelIndex = 0;
            livesRemaining = startingLives;
            SceneManager.LoadScene("MainMenu");
        }
    }

    void Update()
    {
        if (levelComplete && Input.GetKeyDown(KeyCode.Space))
            ContinueAfterLevelComplete();
    }

    //  Death 

    public void PlayerDied()
    {
        if (levelComplete) return;
        livesRemaining--;
        UpdateLivesUI();

        if (livesRemaining <= 0)
            StartCoroutine(GameOverSequence());
        else
            StartCoroutine(ReloadAfterDelay(0.5f));
    }

    IEnumerator ReloadAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        // Reload current level — keeps currentLevelIndex intact
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    IEnumerator GameOverSequence()
    {
        yield return new WaitForSeconds(1.5f);
        currentLevelIndex = 0;
        livesRemaining = startingLives;
        SceneManager.LoadScene("MainMenu");
    }

    // ── Stars ─────────────────────────────────────────────────────────────

    public void StarCollected()
    {
        starsCollected++;
        UpdateStarUI();
    }

    // ── UI Helpers ────────────────────────────────────────────────────────

    void UpdateStarUI()
    {
        if (starText != null) starText.text = $"Stars: {starsCollected}/{totalStars}";
    }

    void UpdateLivesUI()
    {
        if (livesText != null) livesText.text = $"Lives: {livesRemaining}";
    }
}
