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
        world.SetBlock(new Vector3Int(20, 0, 5), BlockType.Stone);
    }
}
