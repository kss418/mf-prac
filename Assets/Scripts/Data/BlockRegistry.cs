using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class BlockRegistry
{
    [SerializeField] private BlockData[] blockData;
    private readonly Dictionary<BlockType, BlockData> blocks = new();

    public void Initialize()
    {
        blocks.Clear();
        foreach (var data in blockData)
            blocks.Add(data.type, data);
    }

    public BlockData GetBlockData(BlockType type)
    {
        return blocks[type];
    }
}
