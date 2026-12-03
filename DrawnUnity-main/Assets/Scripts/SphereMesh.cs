using System.Collections.Generic;
using UnityEngine;

public static class SphereMesh
{
    public static Mesh Build()
    {
        int segments = 12;
        int rings = 8;

        List<Vector3> verts = new List<Vector3>();
        List<int> tris = new List<int>();
        List<Vector2> uvs = new List<Vector2>();

        verts.Add(new Vector3(0f, 0.5f, 0f));
        uvs.Add(new Vector2(0.5f, 1f));

        for (int r = 1; r < rings; r++)
        {
            float phi = Mathf.PI * r / rings;
            float y = 0.5f * Mathf.Cos(phi);
            float radius = 0.5f * Mathf.Sin(phi);

            for (int s = 0; s < segments; s++)
            {
                float theta = 2f * Mathf.PI * s / segments;
                float x = radius * Mathf.Cos(theta);
                float z = radius * Mathf.Sin(theta);

                verts.Add(new Vector3(x, y, z));
                uvs.Add(new Vector2((float)s / segments, (float)r / rings));
            }
        }

        int bottomPole = verts.Count;
        verts.Add(new Vector3(0f, -0.5f, 0f));
        uvs.Add(new Vector2(0.5f, 0f));

        for (int s = 0; s < segments; s++)
        {
            int current = 1 + s;
            int next = 1 + (s + 1) % segments;

            tris.Add(0);
            tris.Add(next);
            tris.Add(current);
        }

        for (int r = 0; r < rings - 2; r++)
        {
            int ringStart = 1 + r * segments;
            int nextRingStart = 1 + (r + 1) * segments;

            for (int s = 0; s < segments; s++)
            {
                int a = ringStart + s;
                int b = ringStart + (s + 1) % segments;
                int c = nextRingStart + s;
                int d = nextRingStart + (s + 1) % segments;

                tris.Add(a);
                tris.Add(b);
                tris.Add(d);

                tris.Add(a);
                tris.Add(d);
                tris.Add(c);
            }
        }

        int lastRing = 1 + (rings - 2) * segments;
        for (int s = 0; s < segments; s++)
        {
            int current = lastRing + s;
            int next = lastRing + (s + 1) % segments;

            tris.Add(current);
            tris.Add(next);
            tris.Add(bottomPole);
        }

        Mesh mesh = new Mesh();
        mesh.vertices = verts.ToArray();
        mesh.triangles = tris.ToArray();
        mesh.uv = uvs.ToArray();
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        return mesh;
    }
}