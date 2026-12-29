using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using UnityEngine.EventSystems;

public class SlotRenderer : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text countText;
    private ItemStack stack;

    public void Initialize(ItemStack stack)
    {
        this.stack = stack;
        stack.changed += Render;
        Render();
    }

    public void Render()
    {
        if (stack.IsEmpty())
            RenderEmpty();
        else if (stack.GetCount() == 1)
            RenderOne();
        else
            RenderMultiple();
    }
    
    private void RenderEmpty()
    {
        icon.enabled = false;
        countText.enabled = false;
    }

    private void RenderOne()
    {   
        icon.enabled = true;
        countText.enabled = false;
        icon.sprite = stack.item.icon;
    }

    private void RenderMultiple()
    {
        icon.enabled = true;
        countText.enabled = true;
        icon.sprite = stack.item.icon;
        countText.text = stack.GetCount().ToString();
    }

    private void OnDestroy()
    {
        if (stack != null)
            stack.changed -= Render;
    }
}
