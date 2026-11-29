using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Reusable UI bar controller for Health and Energy stats (normalized 0 to 1).
/// </summary>
public class StatBarUI : MonoBehaviour
{
    public enum StatType { Health, Energy }

    [Header("Configuration")]
    [SerializeField] private StatType statType = StatType.Health;

    [Header("UI References")]
    [Tooltip("Image component with Image Type set to Filled")]
    [SerializeField] private Image fillImage;

    [Header("Energy Alert")]
    [SerializeField] private RawImage lowEnergyIcon;
    [SerializeField] private GameBalanceConfig balanceConfig;

    private const float IdleOpacity = 0.28f;
    private const float PulsePeriod = 1.6f;
    private float energyLevel = 1f;
    private float pulseTime;

    private void OnEnable()
    {
        if (statType == StatType.Health)
        {
            GameEvents.OnHealthChanged += UpdateBar;
        }
        else
        {
            GameEvents.OnEnergyChanged += UpdateBar;
            if (fillImage != null)
            {
                energyLevel = fillImage.fillAmount;
            }
            pulseTime = 0f;
            SetIconOpacity(IdleOpacity);
        }
    }

    private void OnDisable()
    {
        if (statType == StatType.Health)
        {
            GameEvents.OnHealthChanged -= UpdateBar;
        }
        else
        {
            GameEvents.OnEnergyChanged -= UpdateBar;
        }
    }

    private void Update()
    {
        if (statType != StatType.Energy || lowEnergyIcon == null || balanceConfig == null) return;

        float threshold = balanceConfig.lowEnergyThreshold / 100f;
        if (energyLevel > threshold)
        {
            pulseTime = 0f;
            SetIconOpacity(IdleOpacity);
            return;
        }

        // Hold the dim phase briefly, then return to full brightness.
        float fade = Mathf.Clamp01(pulseTime / 1.15f);
        SetIconOpacity(Mathf.SmoothStep(1f, 0.08f, fade));
        pulseTime = Mathf.Repeat(pulseTime + Time.deltaTime, PulsePeriod);
    }

    private void SetIconOpacity(float opacity)
    {
        if (lowEnergyIcon == null) return;

        Color color = lowEnergyIcon.color;
        color.a = opacity;
        lowEnergyIcon.color = color;
    }

    private void UpdateBar(float normalizedValue)
    {
        float value = Mathf.Clamp01(normalizedValue);
        if (statType == StatType.Energy)
        {
            energyLevel = value;
        }

        if (fillImage != null)
        {
            fillImage.fillAmount = value;
        }
        else
        {
            Debug.LogWarning($"[StatBarUI] Fill Image is not assigned on {gameObject.name}.");
        }
    }
}