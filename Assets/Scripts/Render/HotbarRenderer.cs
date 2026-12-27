using UnityEngine.UI;
using UnityEngine;

public class HotbarRenderer : MonoBehaviour
{
    [SerializeField] private SlotRenderer slotPrefab;
    [SerializeField] private RectTransform selectedIcon;
  
    private const int HotBarSize = 9;
    private Inventory inventory;
    private PlayerInventory playerInventory;
    private readonly SlotRenderer[] slots = new SlotRenderer[HotBarSize];
    
    public void Initialize(Inventory inventory, PlayerInventory playerInventory)
    {
        this.inventory = inventory;
        this.playerInventory = playerInventory;

        inventory.slotChanged += RenderSlot;
        playerInventory.selectionChanged += RenderSelectedSlot;

        for(int index = 0; index < HotBarSize; index++)
        {
            slots[index] = Instantiate(slotPrefab, transform, false);
            RenderSlot(index);
        }
        
        LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)transform);
        selectedIcon.SetAsLastSibling();

        RenderSelectedSlot(playerInventory.selectedIndex);
    }

    private void OnDestroy()
    {
        if (inventory != null)
            inventory.slotChanged -= RenderSlot;
        if (playerInventory != null)
            playerInventory.selectionChanged -= RenderSelectedSlot;
    }

    private void RenderSlot(int index)
    {
        if (index >= slots.Length || index < 0)
            return;
        slots[index].Render(inventory.GetSlot(index));
    }

    private void RenderSelectedSlot(int index)
    {
        selectedIcon.position = slots[index].transform.position;
    }
}
