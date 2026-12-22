using UnityEngine;

public class WorldManager : MonoBehaviour
{
    [SerializeField] private WorldRenderer worldRenderer;
    [SerializeField] private PlayerInteraction playerInteraction;
    [SerializeField] private int chunkWidth = 16;
    [SerializeField] private int chunkHeight = 16;
    [SerializeField] private int chunkDepth = 16;

    private World world;

    void Awake()
    {
        world = new World(chunkWidth, chunkHeight, chunkDepth);
        worldRenderer.Initialize(world);
        playerInteraction.Initialize(world);
    }
    void Start()
    {
        for (int x = 0; x < 8; x++)
        {
            for (int z = 0; z < 8; z++)
            {
                world.SetBlock(new Vector3Int(x, 0, z), BlockType.Stone);
                world.SetBlock(new Vector3Int(x, 1, z), BlockType.Dirt);
            }
        }
    }
}
