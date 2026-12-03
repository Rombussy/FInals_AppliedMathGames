using UnityEngine;

public static class PyramidMesh
{
    public static Mesh Build()
    {
        Mesh mesh = new Mesh();

        Vector3[] vertices = new Vector3[5]
        {
            new Vector3(-0.5f, -0.5f, -0.5f),
            new Vector3(0.5f, -0.5f, -0.5f),
            new Vector3(0.5f, -0.5f, 0.5f),
            new Vector3(-0.5f, -0.5f, 0.5f),
            new Vector3(0f, 0.5f, 0f)
        };

        int[] triangles = new int[18]
        {
            0, 4, 1,
            1, 4, 2,
            2, 4, 3,
            3, 4, 0,
            0, 2, 3,
            0, 1, 2
        };

        Vector2[] uvs = new Vector2[5]
        {
            new Vector2(0f, 0f),
            new Vector2(1f, 0f),
            new Vector2(1f, 1f),
            new Vector2(0f, 1f),
            new Vector2(0.5f, 0.5f)
        };

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.uv = uvs;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        return mesh;
    }
}