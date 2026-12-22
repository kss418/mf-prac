using System;
using UnityEngine;
using System.Collections.Generic;

public class WorldRenderer : MonoBehaviour
{
    [SerializeField] private GameObject blockPrefab;
    [SerializeField] private Material dirtMaterial;
    [SerializeField] private Material stoneMaterial;
    private World world;
    private readonly Dictionary<Vector3Int, ChunkView> chunks = new();

    public void Initialize(World world)
    {
        this.world = world;
        world.blockChanged += RenderBlock;
    }

    void OnDestroy()
    {
        if (world != null)
            world.blockChanged -= RenderBlock;       
    }

    public void RenderBlock(Vector3Int index)
    {
        DeleteBlock(index);
        CreateBlock(index);
    }

    public GameObject GetBlockObject(Vector3Int index)
    {   
        if (!chunks.TryGetValue(world.GridToChunk(index), out ChunkView chunk))
            return null;

        return chunk.GetBlock(world.GridToLocalIndex(index));
    }

    public void SetBlockObject(Vector3Int index, GameObject block)
    {
        ChunkView chunk = GetChunk(world.GridToChunk(index));
        chunk.SetBlock(world.GridToLocalIndex(index), block);
    }

    private ChunkView GetChunk(Vector3Int chunkIndex)
    {
        if (!chunks.TryGetValue(chunkIndex, out ChunkView chunk))
        {
            chunk = new ChunkView(world.chunkWidth, world.chunkHeight, world.chunkDepth);
            chunks.Add(chunkIndex, chunk);
        }
        return chunk;
    }
    private void DeleteBlock(Vector3Int index)
    {
        GameObject block = GetBlockObject(index);
        if (block == null)
            return;

        Destroy(block);
        SetBlockObject(index, null);
    }

    private void CreateBlock(Vector3Int index)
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

        SetBlockObject(index, block);
    }
}
