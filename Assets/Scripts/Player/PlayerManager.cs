using System;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{   
    [SerializeField] private HotbarRenderer hotbarRenderer;
    [SerializeField] private PlayerInteraction playerInteraction;
    [SerializeField] private PlayerInventory playerInventory;
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private PlayerRotation playerRotation;
    [SerializeField] private CameraMovement cameraMovement;
    [SerializeField] private InventoryRenderer inventoryRenderer;

    private Inventory inventory = new();

    public void Initialize(
        World world, 
        BlockRegistry blockRegistry)
    {
        playerInventory.inventoryStateChanged += OnInventoryStateChanged;

        hotbarRenderer.Initialize(inventory, playerInventory);
        playerInteraction.Initialize(world, inventory, playerInventory, blockRegistry);
        inventoryRenderer.Initialize(inventory);
    }

    private void OnInventoryStateChanged(bool open)
    {
        playerInteraction.enabled = !open;
        playerRotation.enabled = !open;
        cameraMovement.enabled = !open;
    }
}
