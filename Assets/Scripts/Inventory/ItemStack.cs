using System;
using UnityPipeline.Microsoft.CodeAnalysis.Diagnostics;

public class ItemStack
{
    public ItemData item { get; private set; }
    private int count;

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

    public bool IsSameItem(ItemData data)
    {
        return !IsEmpty() && item == data;
    }

    public bool IsSame(ItemStack stack)
    {
        if (stack == null)
            return false;
        if (IsEmpty() && stack.IsEmpty())
            return true;
        return item == stack.item && count == stack.count;
    }

    public int Add(ItemData data, int value)
    {
        if (data == null || value <= 0)
            return 0;

        if (!IsEmpty() && item != data)
            return 0;

        int addCount = Math.Min(value, data.maxStack - count);
        if (addCount <= 0)
            return 0;

        item = data;
        count += addCount;
        return addCount;
    }

    public int Remove(ItemData data, int value)
    {
        if (data == null || !IsSameItem(data))
            return 0;
        return Remove(value);
    }

    public int Remove(int value)
    {
        if (value <= 0)
            return 0;

        int removeCount = Math.Min(value, count);
        count -= removeCount;
        if (count == 0)
            item = null;

        return removeCount;
    }
}
