using UnityEngine;
using UnityEngine.InputSystem;
using System;
using UnityEngine.UI;

public class PlayerInventory : MonoBehaviour
{
    [SerializeField] private InputActionReference[] slotActions;
    [SerializeField] private InputActionReference wheelAction;
    [SerializeField] private InputActionReference InventoryAction;
    [SerializeField] private Image inventoryImage;

    public event Action<int> selectionChanged;
    public event Action<bool> inventoryStateChanged;
    public int selectedIndex { get; private set; } = 0;
    
    private bool isInventoryOpened = false;

    void Start()
    {
        SetInventoryOpen(false);
    }

    void OnEnable()
    {
        foreach (var slotAction in slotActions)
            slotAction.action.Enable();
        wheelAction.action.Enable();
        InventoryAction.action.Enable();
    }

    void OnDisable()
    {
        foreach (var slotAction in slotActions)
            slotAction.action.Disable();
        wheelAction.action.Disable();
        InventoryAction.action.Disable();
    }

    void Update()
    {
        if (InventoryAction.action.WasPressedThisFrame())
            SetInventoryOpen(isInventoryOpened ^ true);

        if (isInventoryOpened)
            return;

        for (int index = 0; index < slotActions.Length; index++)
        {
            if (slotActions[index].action.WasPressedThisFrame())
            {
                SelectSlot(index);
                return;
            }
        }

        float scroll = wheelAction.action.ReadValue<float>();
        if (scroll > 0)
            SelectSlot((selectedIndex + 8) % 9);
        else if (scroll < 0)
            SelectSlot((selectedIndex + 1) % 9);
    }

    public void SelectSlot(int index)
    {
        if (index < 0 || index >= 9)
            return;
        if (selectedIndex == index)
            return;
        
        selectionChanged?.Invoke(index);
        selectedIndex = index;
    }

    private void SetInventoryOpen(bool open)
    {
        isInventoryOpened = open;
        inventoryImage.gameObject.SetActive(open);

        Cursor.lockState = open
            ? CursorLockMode.None
            : CursorLockMode.Locked;

        Cursor.visible = open;
        inventoryStateChanged?.Invoke(open);
    }
}
