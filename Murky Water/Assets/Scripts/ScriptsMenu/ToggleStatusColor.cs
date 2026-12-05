
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Toggle))]
public class ToggleStatusColor : MonoBehaviour
{
    [SerializeField] private Image background;
    [SerializeField] private Color enabledColor = Color.green;
    [SerializeField] private Color disabledColor = Color.red;

    private Toggle toggle;

    private void Awake()
    {
        toggle = GetComponent<Toggle>();
        toggle.onValueChanged.AddListener(UpdateColor);
        UpdateColor(toggle.isOn);
    }

    private void OnDestroy()
    {
        if (toggle != null)
            toggle.onValueChanged.RemoveListener(UpdateColor);
    }

    private void UpdateColor(bool isEnabled)
    {
        if (background != null)
            background.color = isEnabled ? enabledColor : disabledColor;
    }
}
