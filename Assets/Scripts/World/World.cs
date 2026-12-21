using UnityEngine;
using System;

public class World
{
    private readonly BlockType[,,] blocks;
    public event Action<Vector3Int> BlockChanged;
    private int width, height, depth;

    public int Width { get; }
    public int Height { get; }
    public int Depth { get; }

    public World(int width, int height, int depth)
    {
        blocks = new BlockType[width, height, depth];
        this.width = width;
        this.height = height;
        this.depth = depth;
    }

    public BlockType GetBlock(Vector3Int vec)
    {
        if (IsOutOfRange(vec))
            return BlockType.Air;
        return blocks[vec.x, vec.y, vec.z];
    }

    public void SetBlock(Vector3Int vec, BlockType type)
    {
        if (IsOutOfRange(vec) || GetBlock(vec) == type)
            return;
        blocks[vec.x, vec.y, vec.z] = type;
        BlockChanged?.Invoke(vec);
    }

    public bool TryPlaceBlock(Vector3Int index, BlockType type)
    {
        if (IsOutOfRange(index) || GetBlock(index) != BlockType.Air)
            return false;
        
        if (type == BlockType.Air)
            return false;

        SetBlock(index, type);
        return true;
    }

    private bool IsOutOfRange(Vector3Int vec)
    {
        if (vec.x < 0 || vec.y < 0 || vec.z < 0)
            return true;
        if (vec.x >= width || vec.y >= height || vec.z >= depth)
            return true;
        return false;
    }
}   
