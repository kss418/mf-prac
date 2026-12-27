using UnityEngine;
using UnityEngine.InputSystem;
using System;

public class PlayerInventory : MonoBehaviour
{
    [SerializeField] private InputActionReference[] slotActions;
    [SerializeField] private InputActionReference wheelAction;

    public event Action<int> selectionChanged;
    public int selectedIndex { get; private set; } = -1;

    void OnEnable()
    {
        foreach (var slotAction in slotActions)
            slotAction.action.Enable();
        wheelAction.action.Enable();
    }

    void OnDisable()
    {
        foreach (var slotAction in slotActions)
            slotAction.action.Disable();
        wheelAction.action.Disable();
    }

    void Update()
    {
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
}
