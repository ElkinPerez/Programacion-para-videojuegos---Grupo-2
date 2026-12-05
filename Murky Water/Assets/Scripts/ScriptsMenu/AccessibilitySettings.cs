
using UnityEngine;

public class AccessibilitySettings : MonoBehaviour
{
    public static AccessibilitySettings Instance { get; private set; }

    private const string CameraShakeKey = "CameraShakeEnabled";

    public bool CameraShakeEnabled { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        CameraShakeEnabled = PlayerPrefs.GetInt(CameraShakeKey, 1) == 1;
    }

    public void SetCameraShakeEnabled(bool enabled)
    {
        CameraShakeEnabled = enabled;

        PlayerPrefs.SetInt(CameraShakeKey, enabled ? 1 : 0);
        PlayerPrefs.Save();
    }
}
