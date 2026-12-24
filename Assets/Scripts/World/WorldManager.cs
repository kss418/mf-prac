using UnityEngine;

public class WorldManager : MonoBehaviour
{
    [SerializeField] private WorldRenderer worldRenderer;
    [SerializeField] private PlayerInteraction playerInteraction;
    [SerializeField] private WorldGenerator worldGenerator;
    [SerializeField] private ChunkLoader chunkLoader;
    [SerializeField] private int chunkWidth = 16;
    [SerializeField] private int chunkHeight = 16;
    [SerializeField] private int chunkDepth = 16;

    private World world;

    void Awake()
    {
        world = new World(chunkWidth, chunkHeight, chunkDepth);
        worldRenderer.Initialize(world);
        playerInteraction.Initialize(world);
        worldGenerator.Initialize(world);
        chunkLoader.Initialize(world, worldGenerator);
    }
}
