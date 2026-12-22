using UnityEngine;
using UnityPipeline.Microsoft.CodeAnalysis.CSharp.Syntax;

public class Chunk
{
    private readonly BlockType[,,] blocks;
    private GameObject[,,] blockViews;
    
    public Chunk(int width, int height, int depth)
    {
        blocks = new BlockType[width, height, depth];
        blockViews = new GameObject[width, height, depth];
    }

    public BlockType GetBlock(Vector3Int localIndex)
    {
        int x = localIndex.x;
        int y = localIndex.y;
        int z = localIndex.z;
        return blocks[x, y, z];
    }

    public void SetBlock(Vector3Int localIndex, BlockType type)
    {
        int x = localIndex.x;
        int y = localIndex.y;
        int z = localIndex.z;
        blocks[x, y, z] = type;
    }

    public GameObject GetBlockView(Vector3Int localIndex)
    {
        int x = localIndex.x;
        int y = localIndex.y;
        int z = localIndex.z;
        return blockViews[x, y, z];
    }

    public void SetBlockView(Vector3Int localIndex, GameObject gameObject)
    {
        int x = localIndex.x;
        int y = localIndex.y;
        int z = localIndex.z;
        blockViews[x, y, z] = gameObject;
    }
}
