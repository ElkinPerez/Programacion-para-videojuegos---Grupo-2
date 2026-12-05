using UnityEngine;

/// Plays the ending music from the moment the outro starts (OnRunCompleted).
/// Place on an always-active object.
public class VictoryMusicController : MonoBehaviour
{
    [Tooltip("Dedicated AudioSource. Set its Output to the Music mixer group.")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioClip clip;
    [SerializeField, Range(0f, 1f)] private float volume = 1f;
    [SerializeField, Min(0.1f)] private float fadeInSeconds = 1.5f;
    [SerializeField, Min(0.1f)] private float fadeOutSeconds = 0.5f;
    [SerializeField] private bool loop = true;

    private float level;
    private float target;

    private void Awake()
    {
        if (musicSource == null)
        {
            Debug.LogError("VictoryMusicController: assign the music AudioSource.", this);
            return;
        }
        musicSource.playOnAwake = false;
        musicSource.volume = 0f;
    }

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

    // Unscaled time, so the fades work even if timeScale changes.
    private void Update()
    {
        if (musicSource == null) return;

        float seconds = target > level ? fadeInSeconds : fadeOutSeconds;
        level = Mathf.MoveTowards(level, target, Time.unscaledDeltaTime / seconds);
        musicSource.volume = level * volume;

        if (target <= 0f && level <= 0f && musicSource.isPlaying) musicSource.Stop();
    }

    // Victory reached: start the ending music together with the outro.
    private void HandleRunCompleted()
    {
        if (musicSource == null || clip == null) return;
        musicSource.clip = clip;
        musicSource.loop = loop;
        musicSource.Play();
        target = 1f;
    }

    // A new run or the menu: fade the ending music out.
    private void HandleGameStateChanged(GameState state)
    {
        if (state == GameState.Countdown || state == GameState.Playing || state == GameState.Menu)
            target = 0f;
    }
}