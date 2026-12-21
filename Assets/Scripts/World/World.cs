using Unity.VisualScripting;
using UnityEngine;

public class World
{
    private readonly BlockType[,,] blocks;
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
        if (IsOutrange(vec))
            return;
        blocks[vec.x, vec.y, vec.z] = block;
    }

    public Vector3Int WorldToGrid(Vector3 position)
    {
        return Vector3Int.FloorToInt(position);
    }

    public Vector3 GridToWorld(Vector3Int index)
    {   
        return (Vector3)index + Vector3.one * 0.5f;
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
