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

    public void Initialize(World world, BlockRegistry blockRegistry)
    {
        this.world = world;
        atlasManager.Initialize(blockRegistry);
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
        TryMarkDirtyChunk(chunkIndex);

        foreach (var dir in Vector3IntUtility.faceDirections)
            TryMarkDirtyChunk(world.GridToChunk(index + dir));
    }

    public void MarkDirtyChunkIndex(Vector3Int chunkIndex) 
    {
        TryMarkDirtyChunk(chunkIndex);
        foreach (var dir in Vector3IntUtility.faceDirections)
        {
            Vector3Int nextChunkIndex = chunkIndex + dir;
            TryMarkDirtyChunk(nextChunkIndex);
        } 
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

    public void CollectLoadedChunk(List<Vector3Int> list)
    {
        foreach (var vector in _chunks.Keys)
        {
            list.Add(vector);
        }
    }

    public bool ContainsChunk(Vector3Int chunkIndex)
    {
        return FindChunkRenderer(chunkIndex) != null;
    }

    private bool TryMarkDirtyChunk(Vector3Int chunkIndex)
    {
        if (!ContainsChunk(chunkIndex))
            return false;
        dirtyChunks.Add(chunkIndex);
        return true;
    }

    public ChunkRenderer CreateChunkRenderer(Vector3Int chunkIndex)
    {
        GameObject obj = new GameObject($"Chunk {chunkIndex}");

        obj.transform.SetParent(transform, false);
        obj.transform.localPosition = world.ChunkToGrid(chunkIndex);
        obj.tag = "Mineable";

        ChunkRenderer chunk = obj.AddComponent<ChunkRenderer>();
        chunk.Initialize(world, chunkIndex, atlasManager);

        obj.GetComponent<MeshRenderer>().sharedMaterial = atlasManager.material;
        _chunks.Add(chunkIndex, chunk);
        MarkDirtyChunkIndex(chunkIndex);
        return chunk;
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
}
