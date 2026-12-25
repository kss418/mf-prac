using UnityEngine;
using System.Collections.Generic;

public class ChunkGenerator : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private int generateDistance = 2;

    private World world;
    private TerrainGenerator terrainGenerator;
    private PlayerChunkQuery playerChunkQuery;

    private readonly List<Vector3Int> chunkIndices = new();
    private readonly HashSet<Vector3Int> generatedChunks = new();

    private Vector3 lastPosition;
    private bool initialized;

    public void Initialize(TerrainGenerator generator, PlayerChunkQuery playerChunkQuery)
    {
        this.terrainGenerator = generator;
        this.playerChunkQuery = playerChunkQuery;
    }

    void Update()
    {
        if (initialized && (player.position - lastPosition).sqrMagnitude < 1f)
            return;

        initialized = true;
        lastPosition = player.position;

        playerChunkQuery.CollectChunkIndices(generateDistance, chunkIndices);
        foreach (var chunkIndex in chunkIndices)
        {
            if (!generatedChunks.Add(chunkIndex))
                continue;
            terrainGenerator.GenerateChunk(chunkIndex);
        }

        chunkIndices.Clear();
    }

}
