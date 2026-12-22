using UnityEngine;
using System;
using System.Collections.Generic;

public class World
{
    private readonly Dictionary<Vector3Int, Chunk> chunks = new();

    public event Action<Vector3Int> blockChanged;
    public int chunkWidth { get; }
    public int chunkHeight { get; }
    public int chunkDepth { get; }

    public World(int chunkWidth, int chunkHeight, int chunkDepth)
    {
        this.chunkWidth = chunkWidth;
        this.chunkHeight = chunkHeight;
        this.chunkDepth = chunkDepth;
    }

    public BlockType GetBlock(Vector3Int index)
    {   
        if (!chunks.TryGetValue(GridToChunk(index), out Chunk chunk))
            return BlockType.Air;

        return chunk.GetBlock(GridToLocalIndex(index));
    }

    public void SetBlock(Vector3Int index, BlockType type)
    {
        Chunk chunk = GetChunk(GridToChunk(index));
        chunk.SetBlock(GridToLocalIndex(index), type);
        blockChanged?.Invoke(index);
    }

    public GameObject GetBlockView(Vector3Int index)
    {
        Chunk chunk = GetChunk(GridToChunk(index));
        return chunk.GetBlockView(GridToLocalIndex(index));
    }

    public void SetBlockView(Vector3Int index, GameObject gameObject)
    {
        Chunk chunk = GetChunk(GridToChunk(index));
        chunk.SetBlockView(GridToLocalIndex(index), gameObject);
    }

    public bool TryPlaceBlock(Vector3Int index, BlockType type)
    {
        if (GetBlock(index) != BlockType.Air)
            return false;
        
        if (type == BlockType.Air)
            return false;

        SetBlock(index, type);
        return true;
    }

    private Chunk GetChunk(Vector3Int chunkIndex)
    {
        if (!chunks.TryGetValue(chunkIndex, out Chunk chunk))
        {
            chunk = new Chunk(chunkWidth, chunkHeight, chunkDepth);
            chunks.Add(chunkIndex, chunk);
        }
        return chunk;
    }

    private Vector3Int GridToLocalIndex(Vector3Int index)
    {
        Vector3Int chunkIndex =  GridToChunk(index);
        return new Vector3Int(
            index.x - chunkIndex.x * chunkWidth,
            index.y - chunkIndex.y * chunkHeight,
            index.z - chunkIndex.z * chunkDepth
        );
    }
    private Vector3Int GridToChunk(Vector3Int index)
    {
        return new Vector3Int(
            FloorDiv(index.x, chunkWidth),
            FloorDiv(index.y, chunkHeight),
            FloorDiv(index.z, chunkDepth)
        );
    }

    private int FloorDiv(int value, int divisor)
    {
        return value / divisor - (value % divisor < 0 ? 1 : 0);
    }
}   
