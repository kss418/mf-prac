using UnityEngine;

public static class WorldUtility
{
    public static Vector3Int WorldToGrid(Vector3 position)
    {
        return Vector3Int.FloorToInt(position);
    }

    public static Vector3 GridToWorld(Vector3Int index)
    {   
        return (Vector3)index + Vector3.one * 0.5f;
    }
}
