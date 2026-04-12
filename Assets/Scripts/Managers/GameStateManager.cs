using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Singleton that orchestrates game state: Playing → Won / Lost.
/// Hooks into PlayerHealth.OnPlayerDied automatically to trigger the Lose screen.
/// Win must be triggered explicitly via TriggerWin() (e.g. after all waves clear).
///
/// Required Scene Objects:
///   - WinPanel  (ResultScreen component) ← assign to winScreen
///   - LosePanel (ResultScreen component) ← assign to loseScreen
///   - Fullscreen Image with CanvasGroup  ← assign to fadeOverlay (optional)
///
/// Canvas Hierarchy (Game Scene):
///   GameCanvas [Screen Space - Overlay]
///     ├── HUDCanvas          (PlayerHUD, MapSearchPopup, etc.)
///     ├── WinPanel           (ResultScreen)    ← starts inactive
///     ├── LosePanel          (ResultScreen)    ← starts inactive
///     └── FadeOverlay        (Image + CanvasGroup, alpha = 0)
/// </summary>
public class GameStateManager : MonoBehaviour
{
    public static GameStateManager Instance { get; private set; }

    [Header("Result Screens")]
    [SerializeField] private ResultScreen winScreen;
    [SerializeField] private ResultScreen loseScreen;

    [Header("Default Messages")]
    [SerializeField] private string defaultWinMessage  = "Mission Complete!";
    [SerializeField] private string defaultLoseMessage = "You Were Eliminated.";

    [Header("Fade Overlay")]
    [Tooltip("Full-screen black image with a CanvasGroup for fade transitions.")]
    [SerializeField] private CanvasGroup fadeOverlay;
    [SerializeField] private float       fadeInDuration   = 0.3f;
    [SerializeField] private float       pauseDelay       = 0.8f; // Seconds before pausing after result

    public enum GameState { Playing, Won, Lost }
    public GameState CurrentState { get; private set; } = GameState.Playing;

    private PlayerHealth playerHealth;

    // ─── Lifecycle ────────────────────────────────────────────────────────────

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;

        Time.timeScale = 1f;

        if (fadeOverlay != null)
        {
            fadeOverlay.alpha          = 1f;
            fadeOverlay.interactable   = false;
            fadeOverlay.blocksRaycasts = false;
        }
    }

    private void Start()
    {
        playerHealth = FindFirstObjectByType<PlayerHealth>();

        if (playerHealth != null)
            playerHealth.OnPlayerDied.AddListener(HandlePlayerDied);

        // Fade in from black on scene load
        if (fadeOverlay != null)
            StartCoroutine(FadeFromBlack());
    }

    private void OnDestroy()
    {
        if (playerHealth != null)
            playerHealth.OnPlayerDied.RemoveListener(HandlePlayerDied);
    }

    // ─── Public API ───────────────────────────────────────────────────────────

    /// <summary>Call this when all waves are cleared or the win condition is met.</summary>
    public void TriggerWin(string message = null)
    {
        if (CurrentState != GameState.Playing) return;
        CurrentState = GameState.Won;

        StartCoroutine(ShowResultAfterDelay(winScreen, message ?? defaultWinMessage));
    }

    /// <summary>Call this to force a loss (PlayerHealth.OnPlayerDied connects automatically).</summary>
    public void TriggerLose(string message = null)
    {
        if (CurrentState != GameState.Playing) return;
        CurrentState = GameState.Lost;

        StartCoroutine(ShowResultAfterDelay(loseScreen, message ?? defaultLoseMessage));
    }

    // ─── Internal ─────────────────────────────────────────────────────────────

    private void HandlePlayerDied()
    {
        TriggerLose();
    }

    private IEnumerator ShowResultAfterDelay(ResultScreen screen, string message)
    {
        // Short dramatic pause before showing the result panel
        yield return new WaitForSecondsRealtime(pauseDelay);

        // Pause the game (ResultScreen uses unscaled time so its animations still play)
        Time.timeScale = 0f;

        screen.Show(message);
    }

    // ─── Scene Transition Fade ────────────────────────────────────────────────

    private IEnumerator FadeFromBlack()
    {
        if (fadeOverlay == null) yield break;

        fadeOverlay.alpha = 1f;
        float elapsed = 0f;
        while (elapsed < fadeInDuration)
        {
            elapsed += Time.deltaTime;
            fadeOverlay.alpha = 1f - Mathf.Clamp01(elapsed / fadeInDuration);
            yield return null;
        }
        fadeOverlay.alpha = 0f;
    }
}
