using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInventory : MonoBehaviour
{
    private Inventory inventory = new();
    private bool isInventoryOpen = false;
    [SerializeField] private InputActionReference inventoryAction;

    void OnEnable()
    {
        inventoryAction.action.Enable();
    }

    void OnDisable()
    {
        inventoryAction.action.Disable();
    }

    void Update()
    {
        
    }

    private void OpenInventory()
    {
        
    }

    private void CloseInventory()
    {
        
    }
}
