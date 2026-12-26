using UnityEngine;

[System.Serializable]
public class AtlasManager
{
    [SerializeField, Min(1)] private int width;
    [SerializeField, Min(1)] private int height;
    [SerializeField] private Material _material;

    public Material material => _material;
    private BlockRegistry blockRegistry;

    public void Initialize(BlockRegistry blockRegistry)
    {
        this.blockRegistry = blockRegistry;
    }

    public AtlasManager(int width, int height)
    {
        this.width = width;
        this.height = height;
    }

    public Vector2 GetLeftDown(BlockType type)
    {
        Vector2Int pos = GetPosition(type);
        return GetUV(pos.x, pos.y);
    }   

    public Vector2 GetLeftUp(BlockType type)
    {
        Vector2Int pos = GetPosition(type);
        return GetUV(pos.x, pos.y + 1);
    }   

    public Vector2 GetRightDown(BlockType type)
    {
        Vector2Int pos = GetPosition(type);
        return GetUV(pos.x + 1, pos.y);
    }   

    public Vector2 GetRightUp(BlockType type)
    {
        Vector2Int pos = GetPosition(type);
        return GetUV(pos.x + 1, pos.y + 1);
    }   

    private Vector2 GetUV(int x, int y)
{
    return new Vector2((float)x / width, (float)y / height);
}

    private Vector2Int GetPosition(BlockType type)
    {
        int index = blockRegistry.GetBlock(type).textureIndex;
        return new Vector2Int(index % width, index / width);
    }
}
