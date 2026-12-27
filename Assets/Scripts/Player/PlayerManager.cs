using System;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{   
    [SerializeField] private HotbarRenderer hotbarRenderer;
    [SerializeField] private PlayerInteraction playerInteraction;
    [SerializeField] private PlayerInventory playerInventory;

    private Inventory inventory = new();

    public void Initialize(
        World world, 
        BlockRegistry blockRegistry, 
        ItemRegistry itemRegistry)
    {
        hotbarRenderer.Initialize(inventory, playerInventory);
        var stone = itemRegistry.GetItem(ItemType.Stone) as BlockItemData;
        playerInteraction.Initialize(world, inventory, playerInventory, blockRegistry, stone);
    }
}
