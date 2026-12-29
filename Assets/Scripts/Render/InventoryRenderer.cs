using UnityEngine;
using UnityEngine.EventSystems;
using System;
using UnityEngine.InputSystem;

public class InventoryRenderer : MonoBehaviour
{
    [SerializeField] private SlotRenderer slotPrefab;
    [SerializeField] private SlotRenderer cursorRenderer;
    [SerializeField] private Transform inventoryGrid;
    [SerializeField] private Transform hotbarGrid;

    private Inventory inventory;
    private SlotRenderer[] slots;

    public void Initialize(Inventory inventory)
    {
        this.inventory = inventory;
        slots = new SlotRenderer[inventory.slots.Count];

        for (int index = 0; index < slots.Length; index++)
        {
            Transform parent = index < 9 ? hotbarGrid : inventoryGrid;
            slots[index] = Instantiate(slotPrefab, parent, false);
            slots[index].GetComponent<SlotInput>().Initialize(index, OnSlotClicked);
            RenderSlot(index);
        }

        inventory.slotChanged += RenderSlot;
        inventory.cursorChanged += RenderCursor;
        RenderCursor();
    }

    private void LateUpdate()
    {
        if (Mouse.current == null)
            return;
        cursorRenderer.transform.position = 
            Mouse.current.position.ReadValue();
    }

    private void RenderCursor()
    {
        cursorRenderer.Render(inventory.cursorStack);    
    }

    private void RenderSlot(int index)
    {
        slots[index].Render(inventory.GetSlot(index));
    }

    private void OnSlotClicked(
        int index, 
        PointerEventData.InputButton button)
    {
        if (button == PointerEventData.InputButton.Left)
            inventory.LeftClickSlot(index);
    }

    private void OnDestroy()
    {
        if (inventory != null)
        {
            inventory.slotChanged -= RenderSlot;
            inventory.cursorChanged -= RenderCursor;
        }       
    }
}
