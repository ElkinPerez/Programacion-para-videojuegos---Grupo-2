using System.Collections;
using TMPro;
using UnityEngine;

/// Shows a visual countdown (3, 2, 1, GO!) with a sound per step while the run is in Countdown.
/// It only listens to events: GameManager keeps owning the timing and the state changes.
public class CountdownUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI label;

    [Header("Audio")]
    [Tooltip("SFX AudioSource (Output = SFX mixer group).")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private SfxEntry tickSound;
    [SerializeField] private SfxEntry goSound;

    [Header("Visual")]
    [SerializeField] private string goText = "GO!";
    [SerializeField, Min(0f)] private float goSeconds = 0.7f;
    [Tooltip("Starting scale of each number; it shrinks to 1 while fading in.")]
    [SerializeField, Min(1f)] private float popScale = 1.6f;

    private Coroutine routine;

    private void Awake() => Hide();

    private void OnEnable()
    {
        GameEvents.OnGameStateChanged += HandleGameStateChanged;
        GameEvents.OnCountdownFinished += HandleCountdownFinished;
    }

    private void OnDisable()
    {
        GameEvents.OnGameStateChanged -= HandleGameStateChanged;
        GameEvents.OnCountdownFinished -= HandleCountdownFinished;
    }

    private void HandleGameStateChanged(GameState state)
    {
        if (state == GameState.Countdown)
        {
            Restart(CountdownRoutine());
        }
        // Playing is excluded: it arrives right before OnCountdownFinished, which shows "GO!".
        else if (state != GameState.Playing && state != GameState.Paused)
        {
            Stop();
            Hide();
        }
    }

    // Countdown ended: swap the last number for "GO!".
    private void HandleCountdownFinished() => Restart(GoRoutine());

    // Splits GameManager's countdown time evenly between the numbers (unscaled time).
    private IEnumerator CountdownRoutine()
    {
        float total = GameManager.Instance != null ? GameManager.Instance.CountdownSeconds : 0f;
        int steps = Mathf.CeilToInt(total);
        if (steps <= 0) yield break;

        float stepSeconds = total / steps;
        for (int n = steps; n >= 1; n--)
        {
            Play(tickSound);
            yield return Pop(n.ToString(), stepSeconds);
        }
    }

    private IEnumerator GoRoutine()
    {
        Play(goSound);
        yield return Pop(goText, goSeconds);
        Hide();
        routine = null;
    }

    // Shows the text with a scale-down + fade-in, then keeps it until the step ends.
    private IEnumerator Pop(string text, float seconds)
    {
        label.text = text;
        float animSeconds = Mathf.Min(0.35f, seconds);
        float t = 0f;
        while (t < seconds)
        {
            t += Time.unscaledDeltaTime;
            float k = animSeconds > 0f ? Mathf.Clamp01(t / animSeconds) : 1f;
            label.alpha = k;
            label.rectTransform.localScale = Vector3.one * Mathf.Lerp(popScale, 1f, k);
            yield return null;
        }
    }

    private void Play(SfxEntry entry)
    {
        if (entry != null && sfxSource != null) entry.PlayOn(sfxSource, false, 1f);
    }

    private void Restart(IEnumerator next)
    {
        Stop();
        if (label != null) routine = StartCoroutine(next);
    }

    private void Stop()
    {
        if (routine != null) StopCoroutine(routine);
        routine = null;
    }

    private void Hide()
    {
        if (label == null) return;
        label.alpha = 0f;
        label.rectTransform.localScale = Vector3.one;
    }
}