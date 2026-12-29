using UnityEngine;
using UnityEngine.EventSystems;
using System;

public class SlotInput : MonoBehaviour, IPointerClickHandler
{
    private int index;
    public Action<int, PointerEventData.InputButton> onClick;

    public void Initialize(
        int index, 
        Action<int, PointerEventData.InputButton> onClick)
    {
        this.index = index;
        this.onClick = onClick;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        onClick?.Invoke(index, eventData.button);
    }
}
