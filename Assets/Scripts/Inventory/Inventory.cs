using System;
using System.Collections.Generic;
using UnityEngine;


public class Inventory
{
    private const int InventorySize = 36;
    private readonly ItemStack[] _slots = new ItemStack[InventorySize];
    public ItemStack cursorStack { get; private set; } = new();

    public IReadOnlyList<ItemStack> slots => _slots;

    public Inventory()
    {
        for (int index = 0;index < InventorySize; index++)
            _slots[index] = new ItemStack();
    }

    public void HandleLeftClick(int index)
    {
        ItemStack slot = _slots[index];
        if (cursorStack.IsSameItem(slot))
            MoveAllToSlot(index);
        else
            cursorStack.Swap(slot);
    }

    public void HandleRightClick(int index)
    {
        if (cursorStack.IsEmpty())
            MoveHalfToCursor(index);
        else
            MoveToSlot(index, 1);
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
            count -= currentCount;
            addCount += currentCount;
        }

        for (int index = 0; index < _slots.Length && count > 0; index++)
        {
            int currentCount = _slots[index].Add(data, count);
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
            count -= currentCount;
            removeCount += currentCount;
        }

        return removeCount;
    }

    public int AddToSlot(int index, int count)
    {
        int addCount = GetSlot(index).Add(count);
        return addCount;
    }

    public int RemoveFromSlot(int index, int count)
    {
        int removeCount = GetSlot(index).Remove(count);
        return removeCount;
    }

    private int RemoveFromCursor(int count)
    {
        int removeCount = cursorStack.Remove(count);
        return removeCount;
    }

    private int MoveToSlot(int index, int count)
    {
        return cursorStack.MoveTo(GetSlot(index), count);
    }
    
    private int MoveAllToSlot(int index)
    {
        return cursorStack.MoveTo(GetSlot(index), cursorStack.GetCount());
    }

    private int MoveHalfToCursor(int index)
    {
        return GetSlot(index).MoveTo(cursorStack, (GetCount(index) + 1) / 2);
    }

    private int MoveToCursor(int index, int count)
    {
        return GetSlot(index).MoveTo(cursorStack, count);
    }
}
