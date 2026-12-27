using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    [SerializeField] private InputActionReference breakAction;
    [SerializeField] private InputActionReference placeAction;
    [SerializeField] private float maxDistance = 3f;

    private World world;
    private Inventory inventory;
    private PlayerInventory playerInventory;
    private BlockRegistry blockRegistry;
    private BlockItemData placementItem;

    private bool breakRequested;
    private bool placeRequested;

    public void Initialize(
        World world, 
        Inventory inventory,
        PlayerInventory playerInventory,
        BlockRegistry blockRegistry,
        BlockItemData placementItem)
    {
        this.world = world;
        this.inventory = inventory;
        this.playerInventory = playerInventory;
        this.blockRegistry = blockRegistry;
        this.placementItem = placementItem;
    }

    void OnEnable()
    {
        breakAction.action.Enable();
        placeAction.action.Enable();
    }

    void OnDisable()
    {
        breakAction.action.Disable();
        placeAction.action.Disable();
    }

    void Update()
    {
        if (breakAction.action.WasPressedThisFrame())
            breakRequested = true;

        if (placeAction.action.WasPressedThisFrame())
            placeRequested = true;
    }

    void FixedUpdate()
    {
        if (!breakRequested && !placeRequested)
            return;

        Transform cam = Camera.main.transform;
        if (Physics.Raycast(cam.position, cam.forward, out RaycastHit hit, maxDistance))
        {
            if (breakRequested)
                BreakBlock(hit);

            if (placeRequested)
                PlaceBlock(hit);
        }

        placeRequested = false;
        breakRequested = false;
    }

    void BreakBlock(RaycastHit hit)
    {
        if (!hit.collider.CompareTag("Mineable"))
        {
            return;
        }
        
        Vector3Int index = WorldUtility.WorldToGrid(hit.point - hit.normal * 0.01f);
        BlockType type = world.GetBlock(index);
        if (type == BlockType.Air)
            return;

        ItemData drop = blockRegistry.GetBlock(type).dropItem;
        if (drop != null && inventory.AddItems(drop, 1) != 1)
            return;

        world.SetBlock(index, BlockType.Air);
    }

    void PlaceBlock(RaycastHit hit)
    {
        Vector3 point = hit.point + hit.normal * 0.01f;
        Vector3Int index = WorldUtility.WorldToGrid(point);
        Vector3 center = WorldUtility.GridToWorld(index);

        if (Physics.CheckBox(center, Vector3.one * 0.49f))
            return;

        if (placementItem != null && placementItem.placeBlock != null)
            world.TryPlaceBlock(index, placementItem.placeBlock.type);
    }
}
