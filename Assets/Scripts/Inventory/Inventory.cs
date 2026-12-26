using System.Collections.Generic;


public class Inventory
{
    private const int InventorySize = 36;
    private readonly ItemStack[] _slots = new ItemStack[InventorySize];
    public IReadOnlyList<ItemStack> slots => _slots;

    public Inventory()
    {
        for (int index = 0;index < InventorySize; index++)
            _slots[index] = new ItemStack();
    }

    public void SwapSlots(int index1, int index2)
    {
        (_slots[index1], _slots[index2]) = (_slots[index2], _slots[index1]);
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
        foreach (var slot in _slots)
        {
            if (count <= 0)
                break;
            if (!slot.IsSameItem(data))
                continue;
            
            int currentCount = slot.Add(data, count);
            count -= currentCount;
            addCount += currentCount;
        }

        foreach (var slot in _slots)
        {
            if (count <= 0)
                break;
            int currentCount = slot.Add(data, count);
            count -= currentCount;
            addCount += currentCount;
        }

        return addCount;
    }

    public int RemoveItems(ItemData data, int count)
    {
        int removeCount = 0;
        foreach (var slot in _slots)
        {
            if (count <= 0)
                break;
            int currentCount = slot.Remove(data, count);
            count -= currentCount;
            removeCount += currentCount;
        }
        return removeCount;
    }

    public int RemoveFromSlot(int index, int count)
    {
        return GetSlot(index).Remove(count);
    }
}
