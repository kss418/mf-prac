using System;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{   
    [SerializeField] private HotbarRenderer hotbarRenderer;
    [SerializeField] private PlayerInteraction playerInteraction;

    private Inventory inventory = new();

    public void Initialize(World world, BlockRegistry blockRegistry, ItemRegistry itemRegistry)
    {
        hotbarRenderer.Initialize(inventory);
        var stone = itemRegistry.GetItem(ItemType.Stone) as BlockItemData;
        playerInteraction.Initialize(world, inventory, blockRegistry, stone);
    }
}
