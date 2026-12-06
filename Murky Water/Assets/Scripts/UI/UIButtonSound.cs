using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// Plays hover and click sounds for a single UI element.
/// Added automatically to every Selectable by UISoundManager.
public class UIButtonSound : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler
{
    private Selectable selectable;

    private void Awake() => selectable = GetComponent<Selectable>();

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (selectable != null && selectable.IsInteractable()) UISoundManager.PlayHover();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (selectable != null && selectable.IsInteractable()) UISoundManager.PlayClick();
    }
}