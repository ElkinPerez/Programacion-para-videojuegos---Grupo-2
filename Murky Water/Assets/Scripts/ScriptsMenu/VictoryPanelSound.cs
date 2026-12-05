using UnityEngine;

/// Plays the victory sound at the moment the victory panel is shown.
public class VictoryPanelSound : MonoBehaviour
{
    [Tooltip("SFX AudioSource (Output = SFX mixer group), same one used as the shared SFX source.")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private SfxEntry victorySound;

    private void OnEnable()
    {
        // Ignore the activation at scene load: only react when the run was really won.
        if (GameManager.Instance == null || GameManager.Instance.CurrentState != GameState.Won) return;
        if (victorySound == null || sfxSource == null) return;

        victorySound.PlayOn(sfxSource, false, 1f);
    }
}