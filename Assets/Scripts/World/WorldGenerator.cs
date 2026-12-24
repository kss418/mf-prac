using UnityEngine;

[System.Serializable]
public class WorldGenerator
{
    [SerializeField] float frequency = 0.05f;
    [SerializeField] int amplitude = 10;
    [SerializeField] int baseHeight = 3;

    public void Generate(World world)
    {
        for (int x = 0; x < 64; x++)
        {
            for (int z = 0; z < 64; z++)
            {
                int height = GetHeight(x, z);
                for (int y = 0; y < height; y++)
                {
                    Vector3Int index = new Vector3Int(x, y, z);
                    world.SetBlock(index, y < 2 ? BlockType.Stone : BlockType.Dirt);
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
