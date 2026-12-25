using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerChunkQuery : MonoBehaviour
{
    [SerializeField] private Transform player;
    private World world;

    public void Initialize(World world)
    {
        this.world = world;
    }

    public float SqrDistanceToChunk(Vector3Int chunkIndex)
    {
        Vector3 size = new Vector3(
            world.chunkWidth,
            world.chunkHeight,
            world.chunkDepth
        );

        Vector3 center = (Vector3)world.ChunkToGrid(chunkIndex) + size * 0.5f;
        Bounds bounds = new Bounds(center, size);
        return bounds.SqrDistance(player.position);
    }

    public bool IsInRange(Vector3Int chunkIndex, float distance)
    {
        return SqrDistanceToChunk(chunkIndex) <= distance * distance;
    }

    public Vector3Int GetPlayerChunkIndex()
    {
        return world.GridToChunk(GetPlayerGridIndex());
    }

    public Vector3Int GetPlayerGridIndex()
    {
        return WorldUtility.WorldToGrid(player.position);
    }

    public void CollectChunkIndices(float distance, List<Vector3Int> chunkIndices)
    {
        Vector3Int origin = GetPlayerChunkIndex();
        for (int sy = 1; sy >= -1; sy -= 2)
        {
            int dy = sy == 1 ? 0 : -1;
            while (IsInRange(origin + new Vector3Int(0, dy, 0), distance))
            {
                for (int sx = 1; sx >= -1; sx -= 2)
                {
                    int dx = sx == 1 ? 0 : -1;
                    Vector2Int previousDZ = Vector2Int.zero;
                    while (true)
                    {
                        Vector2Int dz = GetZRange(origin, dx, dy, previousDZ, distance);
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

    private Vector2Int GetZRange(Vector3Int origin, int dx, int dy, 
        Vector2Int dz, float distance)
    {
        origin += new Vector3Int(dx, dy, 0);
        if (!IsInRange(origin, distance))
            return new Vector2Int(1, -1);

        while (IsInRange(origin + new Vector3Int(0, 0, dz.x - 1), distance))
            dz.x--;
        while (!IsInRange(origin + new Vector3Int(0, 0, dz.x), distance))
            dz.x++;
        while (IsInRange(origin + new Vector3Int(0, 0, dz.y + 1), distance))
            dz.y++;
        while (!IsInRange(origin + new Vector3Int(0, 0, dz.y), distance))
            dz.y--;

        return dz;
    }
}
