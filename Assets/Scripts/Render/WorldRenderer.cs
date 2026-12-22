using System;
using UnityEngine;
using System.Collections.Generic;

public class WorldRenderer : MonoBehaviour
{
    [SerializeField] private GameObject blockPrefab;
    [SerializeField] private Material dirtMaterial;
    [SerializeField] private Material stoneMaterial;
    private World world;
    private readonly Dictionary<Vector3Int, ChunkRenderer> chunks = new();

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
        GetChunkRenderer(index).RenderMesh();
    }

    public ChunkRenderer GetChunkRenderer(Vector3Int index)
    {   
        Vector3Int chunkIndex = world.GridToChunk(index);
        if (!chunks.TryGetValue(chunkIndex, out ChunkRenderer chunk))
            chunk = CreateChunkRenderer(chunkIndex);
        return chunk;
    }

    private ChunkRenderer CreateChunkRenderer(Vector3Int chunkIndex)
    {
        GameObject obj = new GameObject($"Chunk {chunkIndex}");

        obj.transform.SetParent(transform, false);
        obj.transform.localPosition = world.ChunkToGrid(chunkIndex);
        obj.tag = "Mineable";

        ChunkRenderer chunk = obj.AddComponent<ChunkRenderer>();
        chunk.Initialize(world, chunkIndex);

        obj.GetComponent<MeshRenderer>().sharedMaterial = stoneMaterial;
        chunks.Add(chunkIndex, chunk);
        return chunk;
    }
}
