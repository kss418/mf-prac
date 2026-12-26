using UnityEngine;

public class WorldManager : MonoBehaviour
{
    [SerializeField] private WorldRenderer worldRenderer;

    [SerializeField] private PlayerInteraction playerInteraction;

    [SerializeField] private TerrainGenerator terrainGenerator;
    [SerializeField] private ChunkGenerator chunkGenerator;
    [SerializeField] private PlayerChunkQuery playerChunkQuery;
    [SerializeField] private ChunkLoader chunkLoader;

    [SerializeField] private BlockRegistry blockRegistry;

    [SerializeField] private int chunkWidth = 16;
    [SerializeField] private int chunkHeight = 16;
    [SerializeField] private int chunkDepth = 16;

    private World world;

    void Awake()
    {
        world = new World(chunkWidth, chunkHeight, chunkDepth);
        worldRenderer.Initialize(world);
        playerInteraction.Initialize(world);
        terrainGenerator.Initialize(world);
        playerChunkQuery.Initialize(world);
        chunkGenerator.Initialize(terrainGenerator, playerChunkQuery);
        chunkLoader.Initialize(playerChunkQuery, worldRenderer);
        blockRegistry.Initialize();
    }
}
