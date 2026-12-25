using System;
using UnityEngine;
using System.Collections.Generic;

public class WorldRenderer : MonoBehaviour
{
    [SerializeField] private AtlasManager atlasManager;
    private World world;
    private readonly Dictionary<Vector3Int, ChunkRenderer> _chunks = new();
    private readonly HashSet<Vector3Int> dirtyChunks = new();

    public IReadOnlyDictionary<Vector3Int, ChunkRenderer> chunks => _chunks;

    public void Initialize(World world)
    {
        this.world = world;
        world.blockChanged += MarkDirtyChunks;
    }

    void OnDestroy()
    {
        if (world != null)
            world.blockChanged -= MarkDirtyChunks;       
    }

    void LateUpdate()
    {
        foreach (Vector3Int chunkIndex in dirtyChunks)
        {
            ChunkRenderer renderer = FindChunkRenderer(chunkIndex);
            if (renderer != null)
                renderer.RenderMesh();
            
        }
        dirtyChunks.Clear();
    }

    public void MarkDirtyChunks(Vector3Int index)
    {
        Vector3Int chunkIndex = world.GridToChunk(index);
        GetOrCreateChunkRenderer(chunkIndex);
        dirtyChunks.Add(chunkIndex);

        foreach (var dir in Vector3IntUtility.faceDirections)
            dirtyChunks.Add(world.GridToChunk(index + dir));
    }

    public bool RemoveChunkRenderer(Vector3Int chunkIndex)
    {
        if (_chunks.TryGetValue(chunkIndex, out ChunkRenderer chunk))
        {
            Destroy(chunk.gameObject);
            return _chunks.Remove(chunkIndex);
        }
        
        return false;
    }

    private ChunkRenderer FindChunkRenderer(Vector3Int chunkIndex)
    {
        if (!chunks.TryGetValue(chunkIndex, out ChunkRenderer chunk))
            return null;
        return chunk;
    }

    private ChunkRenderer GetOrCreateChunkRenderer(Vector3Int chunkIndex)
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
        _chunks.Add(chunkIndex, chunk);
        return chunk;
    }
}
