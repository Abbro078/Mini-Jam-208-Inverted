using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Attached to the Canvas in the Main Menu scene.
///
/// Required Canvas Hierarchy:
///   MainMenuCanvas
///     ├── TitleText   (TMP_Text)          ← titleText
///     ├── PlayButton  (Button)             ← wire OnClick → OnPlayClicked()
///     └── ExitButton  (Button)             ← wire OnClick → OnExitClicked()
///
/// Scene Setup:
///   Set gameSceneName to the name of your gameplay scene (e.g. "Game").
///   Build Settings must include both scenes.
/// </summary>
public class MainMenuUI : MonoBehaviour
{
    [Header("Scene")]
    [Tooltip("Exact name of the gameplay scene as it appears in Build Settings.")]
    [SerializeField] private string gameSceneName = "Game";

    [Header("References")]
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private Button   playButton;
    [SerializeField] private Button   exitButton;

    [Header("Fade Transition")]
    [SerializeField] private CanvasGroup fadeOverlay;
    [SerializeField] private float       fadeDuration = 0.4f;

    private void Start()
    {
        // Always enter main menu at full speed / unpaused
        Time.timeScale = 1f;

        if (fadeOverlay != null)
            StartCoroutine(FadeIn());
    }

    // ─── Button Callbacks ─────────────────────────────────────────────────────
    // Wire these to your Button's OnClick() in the Inspector.

    public void OnPlayClicked()
    {
        if (fadeOverlay != null)
            StartCoroutine(FadeOutThenLoad(gameSceneName));
        else
            SceneManager.LoadScene(gameSceneName);
    }

    public void OnExitClicked()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    // ─── Fade ─────────────────────────────────────────────────────────────────

    private IEnumerator FadeIn()
    {
        fadeOverlay.alpha = 1f;
        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            fadeOverlay.alpha = 1f - Mathf.Clamp01(elapsed / fadeDuration);
            yield return null;
        }
        fadeOverlay.alpha = 0f;
    }

    private IEnumerator FadeOutThenLoad(string sceneName)
    {
        SetButtonsInteractable(false);
        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            fadeOverlay.alpha = Mathf.Clamp01(elapsed / fadeDuration);
            yield return null;
        }
        SceneManager.LoadScene(sceneName);
    }

    private void SetButtonsInteractable(bool interactable)
    {
        if (playButton != null) playButton.interactable = interactable;
        if (exitButton != null) exitButton.interactable = interactable;
    }
}
