using Unity.VisualScripting;
using UnityEngine;
using System;

public class World
{
    private readonly BlockType[,,] blocks;
    public event Action<Vector3Int> BlockChanged;
    private int width, height, depth;

    public World(int width, int height, int depth)
    {
        blocks = new BlockType[width, height, depth];
        this.width = width;
        this.height = height;
        this.depth = depth;
    }

    public BlockType GetBlock(Vector3Int vec)
    {
        if (IsOutrange(vec))
            return BlockType.Air;
        return blocks[vec.x, vec.y, vec.z];
    }

    public void SetBlock(Vector3Int vec, BlockType block)
    {
        if (IsOutrange(vec) || GetBlock(vec) == block)
            return;
        blocks[vec.x, vec.y, vec.z] = block;
        BlockChanged?.Invoke(vec);
    }

    private bool IsOutrange(Vector3Int vec)
    {
        if (vec.x < 0 || vec.y < 0 || vec.z < 0)
            return true;
        if (vec.x >= width || vec.y >= height || vec.z >= depth)
            return true;
        return false;
    }
}   
