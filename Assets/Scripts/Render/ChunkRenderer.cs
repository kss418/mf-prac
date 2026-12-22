using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine.SocialPlatforms;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider))]
public class ChunkRenderer : MonoBehaviour
{
    private Vector3Int chunkIndex;
    private Mesh mesh;
    private World world;
    private ChunkMeshBuilder chunkMeshBuilder;

    public void Initialize(World world, Vector3Int chunkIndex)
    {
        this.world = world;
        this.chunkIndex = chunkIndex;
        chunkMeshBuilder = new ChunkMeshBuilder();
        mesh = new Mesh();
        GetComponent<MeshFilter>().sharedMesh = mesh;
    }

    public void RenderMesh()
    {   
        mesh.Clear();
        chunkMeshBuilder.Clear();
        BuildMesh();
        chunkMeshBuilder.ApplyMesh(mesh);
        mesh.RecalculateNormals();
        GetComponent<MeshCollider>().sharedMesh = mesh.vertexCount > 0 ? mesh : null;
    }

    private void BuildMesh()
    {
        for (int x = 0;x < world.chunkWidth; x++)
        {
            for (int y = 0; y < world.chunkHeight; y++)
            {
                for (int z = 0; z < world.chunkDepth; z++)
                {
                    Vector3Int localIndex = new Vector3Int(x, y, z);
                    Vector3Int globalIndex = world.ChunkToGrid(chunkIndex) + localIndex;

                    if (world.GetBlock(globalIndex) == BlockType.Air)
                        continue;

                    if (world.GetBlock(globalIndex + Vector3Int.left) == BlockType.Air)
                        chunkMeshBuilder.AddLeft(localIndex);
                    if (world.GetBlock(globalIndex + Vector3Int.right) == BlockType.Air)
                        chunkMeshBuilder.AddRight(localIndex);
                    if (world.GetBlock(globalIndex + Vector3Int.forward) == BlockType.Air)
                        chunkMeshBuilder.AddFront(localIndex);
                    if (world.GetBlock(globalIndex + Vector3Int.back) == BlockType.Air)
                        chunkMeshBuilder.AddBack(localIndex);
                    if (world.GetBlock(globalIndex + Vector3Int.up) == BlockType.Air)
                        chunkMeshBuilder.AddTop(localIndex);
                    if (world.GetBlock(globalIndex + Vector3Int.down) == BlockType.Air)
                        chunkMeshBuilder.AddBottom(localIndex);
                }
            }
        }
    }

    private void OnDestroy()
    {
        if (mesh != null)
            Destroy(mesh);        
    }
}
