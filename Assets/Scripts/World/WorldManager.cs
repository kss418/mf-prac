using UnityEngine;

public class WorldManager : MonoBehaviour
{
    [SerializeField] private WorldRenderer worldRenderer;
    [SerializeField] private TerrainGenerator terrainGenerator;
    [SerializeField] private ChunkGenerator chunkGenerator;
    [SerializeField] private PlayerChunkQuery playerChunkQuery;
    [SerializeField] private ChunkLoader chunkLoader;

    [SerializeField] private int chunkWidth = 16;
    [SerializeField] private int chunkHeight = 16;
    [SerializeField] private int chunkDepth = 16;

    public World world { get; private set; }

    public void Initialize(BlockRegistry blockRegistry)
    {
        world = new World(chunkWidth, chunkHeight, chunkDepth);

        worldRenderer.Initialize(world, blockRegistry);
        terrainGenerator.Initialize(world);
        playerChunkQuery.Initialize(world);
        chunkGenerator.Initialize(terrainGenerator, playerChunkQuery);
        chunkLoader.Initialize(playerChunkQuery, worldRenderer);
    }
}
