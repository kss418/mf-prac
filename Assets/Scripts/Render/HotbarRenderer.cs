using UnityEngine.UI;
using UnityEngine;

public class HotbarRenderer : MonoBehaviour
{
    [SerializeField] private SlotRenderer slotPrefab;
    [SerializeField] private RectTransform selectedIcon;
  
    private const int HotBarSize = 9;
    private PlayerInventory playerInventory;
    private readonly SlotRenderer[] slots = new SlotRenderer[HotBarSize];
    
    public void Initialize(Inventory inventory, PlayerInventory playerInventory)
    {
        this.playerInventory = playerInventory;
        playerInventory.selectionChanged += RenderSelectedSlot;

        for(int index = 0; index < HotBarSize; index++)
        {
            slots[index] = Instantiate(slotPrefab, transform, false);
            slots[index].Initialize(inventory.GetSlot(index));
        }
        
        LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)transform);
        selectedIcon.SetAsLastSibling();

        RenderSelectedSlot(playerInventory.selectedIndex);
    }

    private void RenderSelectedSlot(int index)
    {
        selectedIcon.position = slots[index].transform.position;
    }

    private void OnDestroy()
    {
        if (playerInventory != null)
            playerInventory.selectionChanged -= RenderSelectedSlot;
    }
}
