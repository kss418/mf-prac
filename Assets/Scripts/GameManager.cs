using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private WorldManager worldManager;
    [SerializeField] private PlayerManager playerManager;
    [SerializeField] private BlockRegistry blockRegistry;
    [SerializeField] private ItemRegistry itemRegistry;

    private void Awake()
    {
        itemRegistry.Initialize();
        blockRegistry.Initialize();
        worldManager.Initialize(blockRegistry);
        playerManager.Initialize(worldManager.world, blockRegistry, itemRegistry);
    }
}
