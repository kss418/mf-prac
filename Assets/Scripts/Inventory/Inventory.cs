using System;
using System.Collections.Generic;


public class Inventory
{
    private const int InventorySize = 36;
    private readonly ItemStack[] _slots = new ItemStack[InventorySize];
    public ItemStack cursorStack { get; private set; } = new();

    public IReadOnlyList<ItemStack> slots => _slots;
    public event Action<int> slotChanged;
    public event Action cursorChanged;

    public Inventory()
    {
        for (int index = 0;index < InventorySize; index++)
            _slots[index] = new ItemStack();
    }

    public void LeftClickSlot(int index)
    {
        ItemStack currentStack = _slots[index];
        if (!cursorStack.IsSameItem(currentStack))
            SwapWithCursor(index);
        else
        {
            int count = AddFromSlot(index, cursorStack.GetCount());
            RemoveFromCursor(count);
        }
    }

    private void SwapWithCursor(int index)
    {
        (_slots[index], cursorStack) = (cursorStack, _slots[index]);
        slotChanged?.Invoke(index);
        cursorChanged?.Invoke();
    }

    private void SwapSlots(int index1, int index2)
    {
        (_slots[index1], _slots[index2]) = (_slots[index2], _slots[index1]);
        slotChanged?.Invoke(index1);
        slotChanged?.Invoke(index2);
    }

    public bool IsEmptySlot(int index)
    {
        return _slots[index].IsEmpty();
    }

    public ItemStack GetSlot(int index)
    {
        return _slots[index];    
    }

    public ItemData GetItem(int index)
    {
        if (IsEmptySlot(index))
            return null;
        return GetSlot(index).item;
    }

    public int GetCount(int index)
    {
        return GetSlot(index).GetCount();
    }

    public int AddItems(ItemData data, int count)
    {
        int addCount = 0;

        for (int index = 0; index < _slots.Length && count > 0; index++)
        {
            if (!_slots[index].IsSameItem(data))
                continue;

            int currentCount = _slots[index].Add(data, count);
            if (currentCount != 0)
                slotChanged?.Invoke(index);

            count -= currentCount;
            addCount += currentCount;
        }

        for (int index = 0; index < _slots.Length && count > 0; index++)
        {
            int currentCount = _slots[index].Add(data, count);
            if (currentCount != 0)
                slotChanged?.Invoke(index);

            count -= currentCount;
            addCount += currentCount;
        }

        return addCount;
    }

    public int RemoveItems(ItemData data, int count)
    {
        int removeCount = 0;

        for (int index = 0; index < _slots.Length && count > 0; index++)
        {
            int currentCount = _slots[index].Remove(data, count);
            if (currentCount != 0)
                slotChanged?.Invoke(index);

            count -= currentCount;
            removeCount += currentCount;
        }

        return removeCount;
    }

    public int AddFromSlot(int index, int count)
    {
        int addCount = GetSlot(index).Add(count);
        if (addCount > 0)
            slotChanged?.Invoke(index);
        return addCount;
    }

    public int RemoveFromSlot(int index, int count)
    {
        int removeCount = GetSlot(index).Remove(count);
        if (removeCount > 0)
            slotChanged?.Invoke(index);
        return removeCount;
    }

    private int RemoveFromCursor(int count)
    {
        int removeCount = cursorStack.Remove(count);
        if (removeCount > 0)
            cursorChanged?.Invoke();
        return removeCount;
    }
}
