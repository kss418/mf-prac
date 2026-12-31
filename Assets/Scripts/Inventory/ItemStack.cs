using System;
using UnityEngine;

public class ItemStack
{
    public ItemData item { get; private set; }
    private int count;
    public event Action changed;

    public bool IsEmpty()
    {
        return item == null || count <= 0;
    }

    public int GetCount()
    {
        if(IsEmpty())
            return 0;
        return count;
    }

    public void Swap(ItemStack other)
    {
        if (other == null || other == this || HasSameContents(other))
            return;
        
        (item, other.item) = (other.item, item);
        (count, other.count) = (other.count, count);

        changed?.Invoke();
        other.changed?.Invoke();
    }

    public int MoveTo(ItemStack target, int value)
    {
        if (target == null || target == this || IsEmpty())
            return 0;

        int addCount = target.Add(item, Math.Min(value, GetCount()), false);
        if (addCount == 0)
            return 0;
        Remove(addCount, false);

        changed?.Invoke();
        target.changed?.Invoke();
        return addCount;
    }

    public bool IsSameItem(ItemStack stack)
    {
        return IsSameItem(stack.item);
    }
    public bool IsSameItem(ItemData data)
    {
        return !IsEmpty() && item == data;
    }

    public bool HasSameContents(ItemStack stack)
    {
        if (stack == null)
            return false;
        if (IsEmpty() && stack.IsEmpty())
            return true;
        return item == stack.item && count == stack.count;
    }

    public int Add(ItemData data, int value, bool doEvent = true)
    {
        if (data == null || value <= 0)
            return 0;

        if (!IsEmpty() && !IsSameItem(data))
            return 0;

        item = data;
        return Add(value, doEvent);
    }

    public int Remove(ItemData data, int value, bool doEvent = true)
    {
        if (data == null || !IsSameItem(data))
            return 0;
        return Remove(value, doEvent);
    }

    public int Add(int value, bool doEvent = true)
    {
        if (item == null || value <= 0)
            return 0;
        
        int addCount = Math.Min(value, item.maxStack - count);
        if (addCount <= 0)
            return 0;
        
        count += addCount;

        if (doEvent)
            changed?.Invoke();
        return addCount;
    }

    public int Remove(int value, bool doEvent = true)
    {
        if (item == null || value <= 0)
            return 0;

        int removeCount = Math.Min(value, count);
        count -= removeCount;
        if (count == 0)
            item = null;

        if (doEvent)
            changed?.Invoke();
        return removeCount;
    }
}
