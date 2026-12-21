using UnityEngine;

public class WorldManager : MonoBehaviour
{
    [SerializeField] private WorldView worldView;
    [SerializeField] private PlayerInteraction playerInteraction;
    private World world;

    void Awake()
    {
        world = new World(16, 8, 16);
        worldView.Initialize(world);
        playerInteraction.Initialize(world);
    }
    void Start()
    {
        for (int x = 0; x < world.width; x++)
        {
            for (int z = 0; z < world.depth; z++)
            {
                world.SetBlock(new Vector3Int(x, 0, z), BlockType.Stone);
                world.SetBlock(new Vector3Int(x, 1, z), BlockType.Dirt);
            }
        }
    }
}
