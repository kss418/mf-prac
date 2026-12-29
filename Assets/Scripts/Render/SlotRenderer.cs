using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using UnityEngine.EventSystems;

public class SlotRenderer : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text countText;

    public void Render(ItemStack stack)
    {
        if (stack.IsEmpty())
            RenderEmpty();
        else if (stack.GetCount() == 1)
            RenderOne(stack.item);
        else
            RenderMultiple(stack);
    }
    
    private void RenderEmpty()
    {
        icon.enabled = false;
        countText.enabled = false;
    }

    private void RenderOne(ItemData data)
    {   
        icon.enabled = true;
        countText.enabled = false;
        icon.sprite = data.icon;
    }

    private void RenderMultiple(ItemStack stack)
    {
        icon.enabled = true;
        countText.enabled = true;
        icon.sprite = stack.item.icon;
        countText.text = stack.GetCount().ToString();
    }
}
