using UnityEngine;

public class HotbarRenderer : MonoBehaviour
{
    [SerializeField] private SlotRenderer slotPrefab;

    private const int HotBarSize = 9;
    private Inventory inventory;
    private readonly SlotRenderer[] slots = new SlotRenderer[HotBarSize];
    
    public void Initialize(Inventory inventory)
    {
        this.inventory = inventory;
        inventory.slotChanged += RenderSlot;
        for(int index = 0; index < HotBarSize; index++)
        {
            slots[index] = Instantiate(slotPrefab, transform, false);
            RenderSlot(index);
        }
    }

    private void OnDestroy()
    {
        if (inventory != null)
            inventory.slotChanged -= RenderSlot;
    }

    private void RenderSlot(int index)
    {
        if (index >= slots.Length || index < 0)
            return;
        slots[index].Render(inventory.GetSlot(index));
    }
}
