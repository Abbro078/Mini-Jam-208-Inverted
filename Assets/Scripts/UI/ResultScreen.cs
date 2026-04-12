using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Reusable result screen — attach once to the Win panel and once to the Lose panel.
/// GameStateManager calls Show() with the outcome message; buttons call back into it.
///
/// Required Panel Hierarchy (each panel is a child of the Game scene's UI Canvas):
///   WinPanel (or LosePanel)                  ← this GameObject; starts INACTIVE
///     ├── OutcomeText  (TMP_Text)             ← outcomeText
///     ├── RestartButton (Button)              ← wire OnClick → OnRestartClicked()
///     └── MainMenuButton (Button)             ← wire OnClick → OnMainMenuClicked()
///   (optional) FadeOverlay (Image full-screen black, CanvasGroup) ← shared with GameStateManager
/// </summary>
[RequireComponent(typeof(CanvasGroup))]
public class ResultScreen : MonoBehaviour
{
    [Header("Content")]
    [SerializeField] private TMP_Text outcomeText;
    [Tooltip("Default message shown if Show() is called without an argument.")]
    [SerializeField] private string defaultMessage = "Game Over";

    [Header("Buttons")]
    [SerializeField] private Button restartButton;
    [SerializeField] private Button mainMenuButton;

    [Header("Scene Names")]
    [Tooltip("Exact name of your gameplay scene in Build Settings.")]
    [SerializeField] private string gameSceneName    = "Game";
    [Tooltip("Exact name of your main menu scene in Build Settings.")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    [Header("Presentation")]
    [SerializeField] private float fadeInDuration  = 0.5f;
    [SerializeField] private float slideDistance   = 80f;   // slides down from above

    private CanvasGroup canvasGroup;
    private RectTransform rectTransform;
    private Vector2 restPosition;

    private void Awake()
    {
        canvasGroup   = GetComponent<CanvasGroup>();
        rectTransform = GetComponent<RectTransform>();
        restPosition  = rectTransform.anchoredPosition;

        // Starts hidden — GameStateManager activates at the right time
        canvasGroup.alpha          = 0f;
        canvasGroup.interactable   = false;
        canvasGroup.blocksRaycasts = false;
        gameObject.SetActive(false);
    }

    // ─── Public API ───────────────────────────────────────────────────────────

    /// <summary>Show this result screen with an optional custom message.</summary>
    public void Show(string message = null)
    {
        gameObject.SetActive(true);

        if (outcomeText != null)
            outcomeText.text = string.IsNullOrEmpty(message) ? defaultMessage : message;

        StartCoroutine(AnimateIn());
    }

    // ─── Button Callbacks ─────────────────────────────────────────────────────

    public void OnRestartClicked()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(gameSceneName);
    }

    public void OnMainMenuClicked()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }

    // ─── Animation ────────────────────────────────────────────────────────────

    private IEnumerator AnimateIn()
    {
        canvasGroup.interactable   = false;
        canvasGroup.blocksRaycasts = false;
        canvasGroup.alpha          = 0f;

        Vector2 hiddenPos = restPosition + Vector2.up * slideDistance;
        rectTransform.anchoredPosition = hiddenPos;

        float elapsed = 0f;
        while (elapsed < fadeInDuration)
        {
            elapsed += Time.unscaledDeltaTime; // Unscaled: works even when paused
            float t = Mathf.SmoothStep(0f, 1f, elapsed / fadeInDuration);
            canvasGroup.alpha = t;
            rectTransform.anchoredPosition = Vector2.Lerp(hiddenPos, restPosition, t);
            yield return null;
        }

        canvasGroup.alpha              = 1f;
        rectTransform.anchoredPosition = restPosition;
        canvasGroup.interactable       = true;
        canvasGroup.blocksRaycasts     = true;
    }
}
