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
            slots[index].Initialize(inventory.GetSlot(index));
        }

        cursorRenderer.Initialize(inventory.cursorStack);
    }

    private void LateUpdate()
    {
        if (Mouse.current == null)
            return;
        cursorRenderer.transform.position = 
            Mouse.current.position.ReadValue();
    }

    private void OnSlotClicked(
        int index, 
        PointerEventData.InputButton button)
    {
        if (button == PointerEventData.InputButton.Left)
            inventory.HandleLeftClick(index);
        else if (button == PointerEventData.InputButton.Right)
            inventory.HandleRightClick(index);
    }
}
