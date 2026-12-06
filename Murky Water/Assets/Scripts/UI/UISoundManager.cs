using UnityEngine;
using UnityEngine.UI;

/// Global UI sounds. Finds every Selectable in the scene (including inactive panels)
/// and gives it a UIButtonSound. Place on an always-active object, once per scene.
public class UISoundManager : MonoBehaviour
{
    private static UISoundManager instance;

    [Tooltip("SFX AudioSource (Output = SFX mixer group).")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private SfxEntry hoverSound;
    [SerializeField] private SfxEntry clickSound;

    private void Awake()
    {
        instance = this;

        foreach (Selectable selectable in FindObjectsByType<Selectable>(FindObjectsInactive.Include))
            if (selectable.GetComponent<UIButtonSound>() == null)
                selectable.gameObject.AddComponent<UIButtonSound>();
    }

    private void OnDestroy()
    {
        if (instance == this) instance = null;
    }

    public static void PlayHover() => instance?.Play(instance.hoverSound);
    public static void PlayClick() => instance?.Play(instance.clickSound);

    private void Play(SfxEntry entry)
    {
        if (entry == null || sfxSource == null) return;
        entry.PlayOn(sfxSource, false, 1f);
    }
}