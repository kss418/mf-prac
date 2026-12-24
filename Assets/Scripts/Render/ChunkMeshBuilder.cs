using UnityEngine;
using System.Collections.Generic;
public class ChunkMeshBuilder
{
    private readonly List<Vector3> _vertices = new();
    private readonly List<int> _triangles = new();
    private readonly List<Vector2> _uvs = new();
    private AtlasManager _atlasManager;

    public ChunkMeshBuilder(AtlasManager atlasManager)
    {
        this._atlasManager = atlasManager;
    }

    public void ApplyMesh(Mesh mesh)
    {
        mesh.SetVertices(_vertices);
        mesh.SetTriangles(_triangles, 0);
        mesh.SetUVs(0, _uvs);
    }
    
    public void Clear()
    {
        _vertices.Clear();
        _triangles.Clear();
        _uvs.Clear();
    }

    public void AddLeft(Vector3Int localIndex, BlockType type)
    {
        AddFace(
            localIndex + new Vector3Int(0, 0, 1),
            localIndex + new Vector3Int(0, 1, 1),
            localIndex + new Vector3Int(0, 1, 0),
            localIndex + new Vector3Int(0, 0, 0), type);
    }

    public void AddRight(Vector3Int localIndex, BlockType type)
    {
        AddFace(
            localIndex + new Vector3Int(1, 0, 0),
            localIndex + new Vector3Int(1, 1, 0),
            localIndex + new Vector3Int(1, 1, 1),
            localIndex + new Vector3Int(1, 0, 1), type);
    }

    public void AddTop(Vector3Int localIndex, BlockType type)
    {
        AddFace(
            localIndex + new Vector3Int(0, 1, 0),
            localIndex + new Vector3Int(0, 1, 1),
            localIndex + new Vector3Int(1, 1, 1),
            localIndex + new Vector3Int(1, 1, 0), type);
    }

    public void AddBottom(Vector3Int localIndex, BlockType type)
    {
        AddFace(
            localIndex + new Vector3Int(0, 0, 1),
            localIndex + new Vector3Int(0, 0, 0),
            localIndex + new Vector3Int(1, 0, 0),
            localIndex + new Vector3Int(1, 0, 1), type);
    }

    public void AddFront(Vector3Int localIndex, BlockType type)
    {
        AddFace(
            localIndex + new Vector3Int(1, 0, 1),
            localIndex + new Vector3Int(1, 1, 1),
            localIndex + new Vector3Int(0, 1, 1),
            localIndex + new Vector3Int(0, 0, 1), type);
    }

    public void AddBack(Vector3Int localIndex, BlockType type)
    {
        AddFace(
            localIndex + new Vector3Int(0, 0, 0),
            localIndex + new Vector3Int(0, 1, 0),
            localIndex + new Vector3Int(1, 1, 0),
            localIndex + new Vector3Int(1, 0, 0), type);
    }

    private void AddFace(Vector3Int a, Vector3Int b, Vector3Int c, Vector3Int d, BlockType type)
    {
        int idx = _vertices.Count;
        AddVertices(a, b, c, d);
        AddTriangles(idx);
        AddUvs(type);
    }

    private void AddVertices(Vector3Int a, Vector3Int b, Vector3Int c, Vector3Int d)
    {
        _vertices.Add(a);
        _vertices.Add(b);
        _vertices.Add(c);
        _vertices.Add(d);
    }

    private void AddTriangles(int idx)
    {
        _triangles.Add(idx);
        _triangles.Add(idx + 1);
        _triangles.Add(idx + 2);
        _triangles.Add(idx);
        _triangles.Add(idx + 2);
        _triangles.Add(idx + 3);
    }

    private void AddUvs(BlockType type)
    {
        _uvs.Add(_atlasManager.GetLeftDown(type));
        _uvs.Add(_atlasManager.GetLeftUp(type));
        _uvs.Add(_atlasManager.GetRightUp(type));
        _uvs.Add(_atlasManager.GetRightDown(type));
    }
}
