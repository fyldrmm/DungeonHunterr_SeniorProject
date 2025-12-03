using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Button))]
public class ButtonSound : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler
{
    // Hover
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (SoundManager.Instance != null && GetComponent<Button>().interactable)
        {
            SoundManager.Instance.PlaySound(SoundManager.Instance.buttonHover);
        }
    }

    // Click
    public void OnPointerClick(PointerEventData eventData)
    {
        if (SoundManager.Instance != null && GetComponent<Button>().interactable)
        {
            SoundManager.Instance.PlayClick();
        }
    }
}