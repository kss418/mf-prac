using System;
using UnityEngine;

public class WorldView : MonoBehaviour
{
    private World world;
    [SerializeField] private GameObject blockPrefab;
    [SerializeField] private Material dirtMaterial;
    [SerializeField] private Material stoneMaterial;
    
    void Start()
    {
        world = new World(16, 8, 16);
        for (int x = 0;x < 16;x++)
        {
            for (int y = 0;y < 8; y++)
            {
                for (int z = 0;z < 16; z++)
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

        for (int x = 0;x < 16;x++)
        {
            for (int y = 0;y < 8;y++)
            {
                for (int z = 0;z < 16;z++)
                {
                    Vector3Int now = new Vector3Int(x, y, z);
                    RenderBlock(now);
                }
            }
        }
    }

    void Update()
    {
        for (int x = 0;x < 16;x++)
        {
            for (int y = 0;y < 8;y++)
            {
                for (int z = 0;z < 16;z++)
                {
                    Vector3Int now = new Vector3Int(x, y, z);
                    //RenderBlock(now);
                }
            }
        }
    }

    void RenderBlock(Vector3Int index)
    {
        BlockType type = world.GetBlock(index);
        if (type == BlockType.Air)
            return;

        GameObject block = Instantiate(blockPrefab, world.WorldToGrid(index), Quaternion.identity);
        Renderer renderer = block.GetComponent<Renderer>();

        if (type == BlockType.Dirt)
            renderer.sharedMaterial = dirtMaterial;
        else if (type == BlockType.Stone)
            renderer.sharedMaterial = stoneMaterial;
    }
}
