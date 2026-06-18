using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

/// <summary>
/// Press Escape to toggle pause. Cannot pause if the game is already Won/Lost.
///
/// IMPORTANT: This GameObject must remain ACTIVE in the scene at all times
/// so that Update() can detect the Escape key. Visibility is controlled
/// entirely through the CanvasGroup — no SetActive calls.
///
/// Required Hierarchy:
///   PauseScreen  (this script + CanvasGroup, always ACTIVE)
///     ├── Background  (Image)
///     ├── TitleText   (TMP_Text)     "PAUSED"
///     ├── ResumeButton (Button)      → OnClick: PauseScreen.OnResumeClicked()
///     └── MenuButton   (Button)      → OnClick: PauseScreen.OnMainMenuClicked()
/// </summary>
[RequireComponent(typeof(CanvasGroup))]
public class PauseScreen : MonoBehaviour
{
    [Header("Scene")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    [Header("Animation")]
    [SerializeField] private float fadeInDuration  = 0.2f;
    [SerializeField] private float fadeOutDuration = 0.15f;

    private CanvasGroup canvasGroup;
    private bool isPaused = false;
    private Coroutine animationCoroutine;
    private InputAction pauseAction;

    public bool IsPaused => isPaused;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();

        // Start invisible and non-interactive — GO stays active so input callbacks fire
        canvasGroup.alpha          = 0f;
        canvasGroup.interactable   = false;
        canvasGroup.blocksRaycasts = false;

        // Create the pause action bound to the Escape key (new Input System)
        pauseAction = new InputAction(
            name: "Pause",
            type: InputActionType.Button,
            binding: "<Keyboard>/escape");

        pauseAction.performed += _ => Toggle();
    }

    private void OnEnable()  => pauseAction.Enable();
    private void OnDisable() => pauseAction.Disable();

    // ─── Public API ───────────────────────────────────────────────────────────

    public void Toggle()
    {
        if (GameStateManager.Instance != null &&
            GameStateManager.Instance.CurrentState != GameStateManager.GameState.Playing)
            return;

        if (isPaused) Resume();
        else          Pause();
    }

    public void Pause()
    {
        if (isPaused) return;
        isPaused = true;
        Time.timeScale = 0f;
        Animate(targetAlpha: 1f, fadeInDuration, interactive: true);
    }

    // ─── Button Callbacks ─────────────────────────────────────────────────────

    public void OnResumeClicked() => Resume();

    public void OnMainMenuClicked()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }

    // ─── Internal ─────────────────────────────────────────────────────────────

    private void Resume()
    {
        if (!isPaused) return;
        isPaused = false;
        Time.timeScale = 1f;
        Animate(targetAlpha: 0f, fadeOutDuration, interactive: false);
    }

    private void Animate(float targetAlpha, float duration, bool interactive)
    {
        if (animationCoroutine != null) StopCoroutine(animationCoroutine);
        animationCoroutine = StartCoroutine(FadeRoutine(targetAlpha, duration, interactive));
    }

    private IEnumerator FadeRoutine(float targetAlpha, float duration, bool interactive)
    {
        // Immediately block/unblock raycasts at the start of the transition
        canvasGroup.interactable   = false;
        canvasGroup.blocksRaycasts = targetAlpha > 0f;

        float startAlpha = canvasGroup.alpha;
        float elapsed    = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime; // Works while paused (timeScale = 0)
            canvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, elapsed / duration);
            yield return null;
        }

        canvasGroup.alpha          = targetAlpha;
        canvasGroup.interactable   = interactive;
        canvasGroup.blocksRaycasts = interactive;
    }
}
