using UnityEngine;

public class InventoryRenderer : MonoBehaviour
{
    [SerializeField] private SlotRenderer slotPrefab;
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
            RenderSlot(index);
        }

        inventory.slotChanged += RenderSlot;
    }

    private void RenderSlot(int index)
    {
        slots[index].Render(inventory.GetSlot(index));
    }

    private void OnDestroy()
    {
        if (inventory != null)
            inventory.slotChanged -= RenderSlot;        
    }
}
