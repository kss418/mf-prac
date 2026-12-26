using System;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{   
    [SerializeField] private HotbarRenderer hotbarRenderer;
    [SerializeField] private PlayerInteraction playerInteraction;
    
    private Inventory inventory = new();

    public void Initialize(World world, BlockRegistry blockRegistry)
    {
        hotbarRenderer.Initialize(inventory);
        playerInteraction.Initialize(world, inventory, blockRegistry);
    }
}
