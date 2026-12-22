using UnityEngine;
using System.Collections.Generic;
public class ChunkMeshBuilder
{
    private readonly List<Vector3> _vertices = new();
    private readonly List<int> _triangles = new();
    private readonly List<Vector2> _uvs = new();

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

    public void AddLeft(Vector3Int localIndex)
    {
        AddFace(
            localIndex + new Vector3Int(0, 0, 1),
            localIndex + new Vector3Int(0, 1, 1),
            localIndex + new Vector3Int(0, 1, 0),
            localIndex + new Vector3Int(0, 0, 0));
    }

    public void AddRight(Vector3Int localIndex)
    {
        AddFace(
            localIndex + new Vector3Int(1, 0, 0),
            localIndex + new Vector3Int(1, 1, 0),
            localIndex + new Vector3Int(1, 1, 1),
            localIndex + new Vector3Int(1, 0, 1));
    }

    public void AddTop(Vector3Int localIndex)
    {
        AddFace(
            localIndex + new Vector3Int(0, 1, 0),
            localIndex + new Vector3Int(0, 1, 1),
            localIndex + new Vector3Int(1, 1, 1),
            localIndex + new Vector3Int(1, 1, 0));
    }

    public void AddBottom(Vector3Int localIndex)
    {
        AddFace(
            localIndex + new Vector3Int(0, 0, 1),
            localIndex + new Vector3Int(0, 0, 0),
            localIndex + new Vector3Int(1, 0, 0),
            localIndex + new Vector3Int(1, 0, 1));
    }

    public void AddFront(Vector3Int localIndex)
    {
        AddFace(
            localIndex + new Vector3Int(1, 0, 1),
            localIndex + new Vector3Int(1, 1, 1),
            localIndex + new Vector3Int(0, 1, 1),
            localIndex + new Vector3Int(0, 0, 1));
    }

    public void AddBack(Vector3Int localIndex)
    {
        AddFace(
            localIndex + new Vector3Int(0, 0, 0),
            localIndex + new Vector3Int(0, 1, 0),
            localIndex + new Vector3Int(1, 1, 0),
            localIndex + new Vector3Int(1, 0, 0));
    }

    private void AddFace(Vector3Int a, Vector3Int b, Vector3Int c, Vector3Int d)
    {
        int idx = _vertices.Count;
        _vertices.Add(a);
        _vertices.Add(b);
        _vertices.Add(c);
        _vertices.Add(d);

        _triangles.Add(idx);
        _triangles.Add(idx + 1);
        _triangles.Add(idx + 2);
        _triangles.Add(idx);
        _triangles.Add(idx + 2);
        _triangles.Add(idx + 3);

        _uvs.Add(new Vector2(0, 0));
        _uvs.Add(new Vector2(0, 1));
        _uvs.Add(new Vector2(1, 1));
        _uvs.Add(new Vector2(1, 0));
    }
}
