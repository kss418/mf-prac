using System.Collections.Generic;
using System.IO.Compression;
using UnityEngine;

public class ChunkLoader : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private int renderDistance = 2;

    private World world;
    private WorldGenerator worldGenerator;
    private readonly HashSet<Vector3Int> chunkIndices = new();
    private readonly HashSet<Vector3Int> generatedChunks = new();

    private Vector3 lastPosition;
    private bool initialized;

    public void Initialize(World world, WorldGenerator generator)
    {
        this.world = world;
        this.worldGenerator = generator;
    }

    void Update()
    {
        if (initialized && (player.position - lastPosition).sqrMagnitude < 1f)
            return;

        initialized = true;
        lastPosition = player.position;

        GetChunkIndices();
        foreach (var chunkIndex in chunkIndices)
        {
            if (!generatedChunks.Add(chunkIndex))
                continue;
            worldGenerator.GenerateChunk(chunkIndex);
        }
        chunkIndices.Clear();
    }

    private void GetChunkIndices()
    {
        Vector3Int origin = GetPlayerChunkIndex();
        for (int sy = 1; sy >= -1; sy -= 2)
        {
            int dy = sy == 1 ? 0 : -1;
            while (IsInRange(origin + new Vector3Int(0, dy, 0)))
            {
                for (int sx = 1; sx >= -1; sx -= 2)
                {
                    int dx = sx == 1 ? 0 : -1;
                    Vector2Int previousDZ = Vector2Int.zero;
                    while (true)
                    {
                        Vector2Int dz = GetPossibleZ(origin, dx, dy, previousDZ);
                        if (dz.x > dz.y)
                            break;

                        for (int z = dz.x; z <= dz.y; z++)
                            chunkIndices.Add(origin + new Vector3Int(dx, dy, z));

                        previousDZ = dz;
                        dx += sx;
                    }
                }

                dy += sy;
            }
        }
    }

    private Vector2Int GetPossibleZ(
    Vector3Int origin, int dx, int dy, Vector2Int dz)
    {
        origin += new Vector3Int(dx, dy, 0);
        if (!IsInRange(origin))
            return new Vector2Int(1, -1);

        while (IsInRange(origin + new Vector3Int(0, 0, dz.x - 1)))
            dz.x--;
        while (!IsInRange(origin + new Vector3Int(0, 0, dz.x)))
            dz.x++;
        while (IsInRange(origin + new Vector3Int(0, 0, dz.y + 1)))
            dz.y++;
        while (!IsInRange(origin + new Vector3Int(0, 0, dz.y)))
            dz.y--;

        return dz;
    }

    private bool IsInRange(Vector3Int chunkIndex)
    {
        Vector3 size = new Vector3(
            world.chunkWidth,
            world.chunkHeight,
            world.chunkDepth
        );

        Vector3 center = (Vector3)world.ChunkToGrid(chunkIndex) + size * 0.5f;
        Bounds bounds = new Bounds(center, size);
        return bounds.SqrDistance(player.position) <= renderDistance * renderDistance;
    }

    private Vector3Int GetPlayerChunkIndex()
    {
        return world.GridToChunk(GetPlayerIndex());
    }

    private Vector3Int GetPlayerIndex()
    {
        return WorldUtility.WorldToGrid(player.position);
    }
}
