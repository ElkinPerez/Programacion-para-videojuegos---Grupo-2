using System;
using System.Collections;
using UnityEngine;

/// One subtitle of the victory sequence.
[Serializable]
public class OutroLine
{
    public CanvasGroup text;
    [Min(0f)] public float holdSeconds = 2.5f;
}

/// Fades in a full-screen image when the run is completed, then shows its subtitles one after another.
/// The image never fades out: the victory panel is drawn on top of it.
/// Place on an always-active object. Assign the image CanvasGroup; subtitles go as its children.
public class VictoryBackdropUI : MonoBehaviour
{
    [SerializeField] private CanvasGroup backdrop;
    [SerializeField] private OutroLine[] lines;
    [SerializeField, Min(0f)] private float backdropFadeInSeconds = 1.2f;
    [SerializeField, Min(0f)] private float textFadeSeconds = 0.6f;

    private Coroutine routine;

    // Total time of the sequence. EndScreenUI uses it as the delay before the victory panel.
    public float TotalDuration
    {
        get
        {
            float total = backdropFadeInSeconds;
            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].text == null) continue;
                total += textFadeSeconds + lines[i].holdSeconds;   // fade in + hold
                if (i < lines.Length - 1) total += textFadeSeconds; // fade out before the next one
            }
            return total;
        }
    }

    private void Awake() => Hide();

    private void OnEnable()
    {
        GameEvents.OnRunCompleted += HandleRunCompleted;
        GameEvents.OnGameStateChanged += HandleGameStateChanged;
    }

    private void OnDisable()
    {
        GameEvents.OnRunCompleted -= HandleRunCompleted;
        GameEvents.OnGameStateChanged -= HandleGameStateChanged;
    }

    // Victory reached: start the sequence.
    private void HandleRunCompleted()
    {
        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(Sequence());
    }

    // A new run or the menu: hide everything again.
    private void HandleGameStateChanged(GameState state)
    {
        if (state == GameState.Countdown || state == GameState.Playing || state == GameState.Menu)
        {
            if (routine != null) StopCoroutine(routine);
            routine = null;
            Hide();
        }
    }

    // Unscaled time, so everything works even if timeScale changes.
    private IEnumerator Sequence()
    {
        yield return Fade(backdrop, 0f, 1f, backdropFadeInSeconds);

        CanvasGroup previous = null;
        foreach (OutroLine line in lines)
        {
            if (line.text == null) continue;

            // Swap subtitles: previous one out, next one in.
            if (previous != null) yield return Fade(previous, 1f, 0f, textFadeSeconds);
            yield return Fade(line.text, 0f, 1f, textFadeSeconds);
            previous = line.text;

            yield return Wait(line.holdSeconds);
        }
        routine = null;
    }

    private static IEnumerator Fade(CanvasGroup target, float from, float to, float seconds)
    {
        float t = 0f;
        while (t < seconds)
        {
            t += Time.unscaledDeltaTime;
            target.alpha = Mathf.Lerp(from, to, t / seconds);
            yield return null;
        }
        target.alpha = to;
    }

    private static IEnumerator Wait(float seconds)
    {
        float t = 0f;
        while (t < seconds)
        {
            t += Time.unscaledDeltaTime;
            yield return null;
        }
    }

    // Invisible and non-blocking, so it never covers the victory buttons.
    private void Hide()
    {
        if (backdrop == null) return;
        backdrop.alpha = 0f;
        backdrop.blocksRaycasts = false;
        backdrop.interactable = false;
        foreach (OutroLine line in lines)
            if (line.text != null) line.text.alpha = 0f;
    }
}