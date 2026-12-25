using Unity.VisualScripting;
using UnityEngine;

[System.Serializable]
public class TerrainGenerator
{
    [SerializeField] float frequency = 0.05f;
    [SerializeField] int amplitude = 10;
    [SerializeField] int baseHeight = 3;
    private World world;

    public void Initialize(World world)
    {
        this.world = world;
    }

    public void GenerateChunk(Vector3Int chunkIndex)
    {
        Vector3Int origin = world.ChunkToGrid(chunkIndex);
        for (int x = 0; x < world.chunkWidth; x++)
        {
            for (int z = 0; z < world.chunkDepth; z++)
            {   
                int height = GetHeight(origin.x + x, origin.z + z);
                for (int y = 0; y < world.chunkHeight; y++)
                {
                    if (origin.y + y > height)
                        break;

                    Vector3Int index = new Vector3Int(origin.x + x, origin.y + y, origin.z + z);
                    world.SetBlock(index, index.y < height - 1 ? BlockType.Stone : BlockType.Dirt);
                }
            }
        }
    }

    private int GetHeight(int x, int z)
    {
        float noise = Mathf.PerlinNoise(x * frequency, z * frequency);
        return baseHeight + Mathf.FloorToInt(noise * amplitude);
    }
}
