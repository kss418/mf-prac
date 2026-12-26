using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private WorldManager worldManager;
    [SerializeField] private PlayerManager playerManager;
    [SerializeField] private BlockRegistry blockRegistry;

    private void Awake()
    {
        blockRegistry.Initialize();
        worldManager.Initialize();
        playerManager.Initialize(worldManager.world, blockRegistry);
    }
}
