using UnityEngine;

public class ChunkView
{
    private readonly GameObject[,,] blockViews;
    
    public ChunkView(int width, int height, int depth)
    {
        blockViews = new GameObject[width, height, depth];
    }

    public GameObject GetBlock(Vector3Int localIndex)
    {
        int x = localIndex.x;
        int y = localIndex.y;
        int z = localIndex.z;
        return blockViews[x, y, z];
    }

    public void SetBlock(Vector3Int localIndex, GameObject block)
    {
        int x = localIndex.x;
        int y = localIndex.y;
        int z = localIndex.z;
        blockViews[x, y, z] = block;
    }
}
