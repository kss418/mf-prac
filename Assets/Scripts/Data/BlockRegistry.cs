using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class BlockRegistry
{
    [SerializeField] private BlockData[] blockData;
    private readonly Dictionary<BlockType, BlockData> blocks = new();

    public void Initialize()
    {
        blocks.Clear();
        foreach (var block in blockData)
            blocks.Add(block.type, block);
    }

    public BlockData GetBlock(BlockType type)
    {
        return blocks[type];
    }
}
