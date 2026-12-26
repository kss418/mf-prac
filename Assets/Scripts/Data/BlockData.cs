using UnityEngine;

[CreateAssetMenu(fileName = "BlockData", menuName = "Scriptable Objects/BlockData")]
public class BlockData : ScriptableObject
{
    public BlockType type;
    public int textureIndex;
    public ItemData dropItem;
}
