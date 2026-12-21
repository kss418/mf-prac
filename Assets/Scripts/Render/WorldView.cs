using System;
using UnityEngine;

public class WorldView : MonoBehaviour
{
    private World world;
    private GameObject[,,] blockView;
    [SerializeField] private GameObject blockPrefab;
    [SerializeField] private Material dirtMaterial;
    [SerializeField] private Material stoneMaterial;
    
    void Start()
    {
        world = new World(16, 8, 16);
        blockView = new GameObject[16, 8, 16];
        world.BlockChanged += RenderBlock;
        for (int x = 0;x < 16;x++)
        {
            for (int y = 0;y < 8;y++)
            {
                for (int z = 0;z < 16;z++)
                {
                    Vector3Int now = new Vector3Int(x, y, z);

                    if (y == 0)
                    {
                        world.SetBlock(now, BlockType.Stone);
                    }
                    else if (y == 1)
                    {
                        world.SetBlock(now, BlockType.Dirt);
                    }
                    else
                    {
                        world.SetBlock(now, BlockType.Air);
                    }
                }
            }
        }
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
