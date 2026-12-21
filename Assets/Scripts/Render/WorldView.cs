using System;
using UnityEngine;

public class WorldView : MonoBehaviour
{
    private GameObject[,,] blockView;
    [SerializeField] private GameObject blockPrefab;
    [SerializeField] private Material dirtMaterial;
    [SerializeField] private Material stoneMaterial;
    private World world;

    public void Initialize(World world)
    {
        this.world = world;
        blockView = new GameObject[world.Width, world.Height, world.Depth];
        world.BlockChanged += RenderBlock;
    }

    void OnDestroy()
    {
        if (world != null)
            world.BlockChanged -= RenderBlock;       
    }

    void RenderBlock(Vector3Int index)
    {
        DeleteBlock(index);
        CreateBlock(index);
    }

    void DeleteBlock(Vector3Int index)
    {
        GameObject block = blockView[index.x, index.y, index.z];
        if (block == null)
            return;

        Destroy(block);
        blockView[index.x, index.y, index.z] = null;
    }

    void CreateBlock(Vector3Int index)
    {
        BlockType type = world.GetBlock(index);
        if (type == BlockType.Air)
            return;

        Vector3 position = WorldUtility.GridToWorld(index);
        GameObject block = Instantiate(blockPrefab, position, Quaternion.identity);
        Renderer renderer = block.GetComponent<Renderer>();

        if (type == BlockType.Dirt)
            renderer.sharedMaterial = dirtMaterial;
        else if (type == BlockType.Stone)
            renderer.sharedMaterial = stoneMaterial;

        blockView[index.x, index.y, index.z] = block;
    }
}
