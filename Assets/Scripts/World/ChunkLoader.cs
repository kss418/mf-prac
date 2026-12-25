using System.Collections.Generic;
using UnityEngine;

public class ChunkLoader : MonoBehaviour
{
    [SerializeField] private int loadDistance = 2;
    [SerializeField] private int unloadDistance = 2;

    private PlayerChunkQuery playerChunkQuery;
    private WorldRenderer worldRenderer;

    private readonly List<Vector3Int> chunkIndices = new();
    private readonly List<Vector3Int> loadedChunks = new();

    public void Initialize(PlayerChunkQuery playerChunkQuery, WorldRenderer renderer)
    {
        this.playerChunkQuery = playerChunkQuery;
        this.worldRenderer = renderer;
    }

    void Update()
    {
        LoadChunk();
        UnloadChunk();
    }

    private void LoadChunk()
    {
        playerChunkQuery.CollectChunkIndices(loadDistance, chunkIndices);
        foreach (var chunkIndex in chunkIndices)
        {
            if (worldRenderer.ContainsChunk(chunkIndex))
                continue;
            worldRenderer.CreateChunkRenderer(chunkIndex);
        }
        chunkIndices.Clear();
    }

    private void UnloadChunk()
    {
        worldRenderer.CollectLoadedChunk(loadedChunks);
        foreach (var chunkIndex in loadedChunks)
        {
            if (!playerChunkQuery.IsInRange(chunkIndex, unloadDistance))
                worldRenderer.RemoveChunkRenderer(chunkIndex);
        }
        loadedChunks.Clear();
    }
}
