using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class ItemRegistry
{
    [SerializeField] private ItemData[] itemData;
    private readonly Dictionary<int, ItemData> registry = new();

    public void Initialize()
    {
        registry.Clear();
        foreach (var data in itemData)
            registry.Add(data.id, data);
    }

    public ItemData GetItem(ItemType type)
    {
        return GetItem((int)type);
    }

    public ItemData GetItem(int id)
    {
        return registry[id];
    }
}
