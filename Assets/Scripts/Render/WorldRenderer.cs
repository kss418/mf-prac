using System;
using UnityEngine;
using System.Collections.Generic;

public class WorldRenderer : MonoBehaviour
{
    [SerializeField] private Material dirtMaterial;
    [SerializeField] private Material stoneMaterial;
    [SerializeField] private AtlasManager atlasManager;
    private World world;
    private readonly Dictionary<Vector3Int, ChunkRenderer> chunks = new();
    private readonly HashSet<Vector3Int> dirtyChunks = new();

    public void Initialize(World world)
    {
        this.world = world;
        world.blockChanged += AddDirtyChunks;
    }

    void OnDestroy()
    {
        if (world != null)
            world.blockChanged -= AddDirtyChunks;       
    }

    void LateUpdate()
    {
        foreach (Vector3Int chunkIndex in dirtyChunks)
        {
            ChunkRenderer renderer = TryGetChunkRenderer(chunkIndex);
            if (renderer != null)
                renderer.RenderMesh();
            
        }
        dirtyChunks.Clear();
    }

    private void AddDirtyChunks(Vector3Int index)
    {
        Vector3Int chunkIndex = world.GridToChunk(index);
        GetChunkRenderer(chunkIndex);
        dirtyChunks.Add(chunkIndex);

        foreach (var dir in Vector3IntUtility.faceDirections)
            dirtyChunks.Add(world.GridToChunk(index + dir));
    }

    private ChunkRenderer TryGetChunkRenderer(Vector3Int chunkIndex)
    {
        if (!chunks.TryGetValue(chunkIndex, out ChunkRenderer chunk))
            return null;
        return chunk;
    }

    private ChunkRenderer GetChunkRenderer(Vector3Int chunkIndex)
    {   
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
        chunk.Initialize(world, chunkIndex, atlasManager);

        obj.GetComponent<MeshRenderer>().sharedMaterial = atlasManager.material;
        chunks.Add(chunkIndex, chunk);
        return chunk;
    }
}
