using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Animated popup shown when the kill threshold is reached.
/// Slides in from the top and fades out after a configurable duration.
/// 
/// Required Hierarchy (child of the HUD Canvas, starts inactive):
///   MapSearchPopup (this script)
///     ├── Panel (Image, semi-transparent dark background)
///     │     ├── TitleText (TMP_Text) ← popupTitleText  "! POWER SURGE !"
///     │     └── BodyText  (TMP_Text) ← popupBodyText   "Search the map for the collectible!"
///     └── (CanvasGroup on the root for fade control)
/// </summary>
[RequireComponent(typeof(CanvasGroup))]
public class MapSearchPopup : MonoBehaviour
{
    [Header("Text Content")]
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text bodyText;
    [SerializeField] private string   titleString = "! POWER SURGE !";
    [SerializeField] private string   bodyString  = "A collectible has appeared — search the map!";

    [Header("Timing")]
    [SerializeField] private float displayDuration = 3.5f;
    [SerializeField] private float fadeInDuration  = 0.35f;
    [SerializeField] private float fadeOutDuration = 0.5f;

    [Header("Slide Animation")]
    [SerializeField] private float slideDistance = 60f; // pixels to slide in from top

    private CanvasGroup canvasGroup;
    private RectTransform rectTransform;
    private Vector2 restPosition;
    private Coroutine activeRoutine;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        rectTransform = GetComponent<RectTransform>();
        restPosition = rectTransform.anchoredPosition;

        if (titleText != null) titleText.text = titleString;
        if (bodyText  != null) bodyText.text  = bodyString;

        // Start hidden
        canvasGroup.alpha = 0f;
        gameObject.SetActive(false);
    }

    /// <summary>Shows the popup. Safe to call while already showing — restarts the timer.</summary>
    public void Show()
    {
        if (activeRoutine != null) StopCoroutine(activeRoutine);
        activeRoutine = StartCoroutine(PopupSequence());
    }

    private IEnumerator PopupSequence()
    {
        gameObject.SetActive(true);
        canvasGroup.alpha = 0f;

        Vector2 hiddenPos = restPosition + Vector2.up * slideDistance;
        rectTransform.anchoredPosition = hiddenPos;

        // ── Slide + Fade In ──
        float elapsed = 0f;
        while (elapsed < fadeInDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / fadeInDuration;
            canvasGroup.alpha = Mathf.SmoothStep(0f, 1f, t);
            rectTransform.anchoredPosition = Vector2.Lerp(hiddenPos, restPosition, t);
            yield return null;
        }

        canvasGroup.alpha = 1f;
        rectTransform.anchoredPosition = restPosition;

        // ── Hold ──
        yield return new WaitForSeconds(displayDuration);

        // ── Fade Out ──
        elapsed = 0f;
        while (elapsed < fadeOutDuration)
        {
            elapsed += Time.deltaTime;
            canvasGroup.alpha = Mathf.SmoothStep(1f, 0f, elapsed / fadeOutDuration);
            yield return null;
        }

        canvasGroup.alpha = 0f;
        gameObject.SetActive(false);
        activeRoutine = null;
    }
}
