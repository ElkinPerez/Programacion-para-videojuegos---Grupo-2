using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

/// One entry of the intro sequence: a full-screen image with its text inside.
[Serializable]
public class IntroSlide
{
    public CanvasGroup content;
    [Min(0f)] public float fadeInSeconds = 1f;
    [Min(0f)] public float holdSeconds = 2.5f;
}

/// One-time intro screen made of a sequence of slides. Plays them in order, fades out,
/// then starts the run via callback.
/// Place on the intro panel (CanvasGroup + opaque black background Image) and keep it active.
/// Slides must be children of this panel; later slides go lower in the hierarchy (drawn on top).
[RequireComponent(typeof(CanvasGroup))]
public class IntroScreenUI : MonoBehaviour
{
    // Survives scene reloads, so the intro only plays once per session.
    private static bool alreadyPlayed;

    [SerializeField] private IntroSlide[] slides;
    [SerializeField, Min(0f)] private float fadeOutSeconds = 1f;
    [SerializeField] private bool allowSkip = true;

    private CanvasGroup group;

    public bool WillPlay => !alreadyPlayed;

    // Resets the flag when the application starts (also covers disabled Domain Reload).
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatic() => alreadyPlayed = false;

    public static void ResetPlayed() => alreadyPlayed = false;

    private void Awake()
    {
        group = GetComponent<CanvasGroup>();
        if (alreadyPlayed)
        {
            gameObject.SetActive(false);
            return;
        }

        group.alpha = 1f;
        group.blocksRaycasts = true;

        // Every slide starts invisible; the sequence reveals them one by one.
        foreach (IntroSlide slide in slides)
            if (slide.content != null) slide.content.alpha = 0f;
    }

    // Called by GameManager; onFinished starts the run once the final fade ends.
    public void Play(Action onFinished) => StartCoroutine(Routine(onFinished));

    // Any key, left click or touch skips the current hold.
    private static bool SkipPressed() =>
        (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame) ||
        (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) ||
        (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame);

    private IEnumerator Routine(Action onFinished)
    {
        alreadyPlayed = true;
        CanvasGroup previous = null;

        foreach (IntroSlide slide in slides)
        {
            if (slide.content == null) continue;

            // New slide fades in over the previous one, so the game is never visible in between.
            yield return Fade(slide.content, 0f, 1f, slide.fadeInSeconds);
            if (previous != null) previous.alpha = 0f;
            previous = slide.content;

            // Hold phase: wait holdSeconds or until the player skips.
            float t = 0f;
            while (t < slide.holdSeconds && !(allowSkip && SkipPressed()))
            {
                t += Time.unscaledDeltaTime;
                yield return null;
            }
        }

        // Only now the whole panel fades out, revealing the game.
        yield return Fade(group, 1f, 0f, fadeOutSeconds);

        group.blocksRaycasts = false;
        gameObject.SetActive(false);
        onFinished?.Invoke();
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
}