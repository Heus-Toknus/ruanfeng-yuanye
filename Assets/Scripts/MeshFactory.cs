using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Small mesh builders used to assemble 小晴 and the meadow at runtime.
/// </summary>
public static class MeshFactory
{
    public static Mesh MakeSphere(float radius, int slices, int stacks)
    {
        return MakeEllipsoid(new Vector3(radius, radius, radius), slices, stacks);
    }

    public static Mesh MakeEllipsoid(Vector3 radius, int slices, int stacks)
    {
        slices = Mathf.Max(3, slices);
        stacks = Mathf.Max(2, stacks);
        var verts = new List<Vector3>();
        var norms = new List<Vector3>();
        var uvs = new List<Vector2>();
        var tris = new List<int>();

        for (int t = 0; t <= stacks; t++)
        {
            float v = (float)t / stacks;
            float polar = v * Mathf.PI;
            float sy = -Mathf.Cos(polar);
            float sr = Mathf.Sin(polar);
            for (int s = 0; s <= slices; s++)
            {
                float u = (float)s / slices;
                // u = 0.5 faces +Z so a face texture is easy to paint.
                float ang = u * Mathf.PI * 2f - Mathf.PI;
                var n = new Vector3(Mathf.Sin(ang) * sr, sy, Mathf.Cos(ang) * sr);
                verts.Add(new Vector3(n.x * radius.x, n.y * radius.y, n.z * radius.z));
                norms.Add(new Vector3(n.x / Mathf.Max(1e-4f, radius.x), n.y / Mathf.Max(1e-4f, radius.y), n.z / Mathf.Max(1e-4f, radius.z)).normalized);
                uvs.Add(new Vector2(u, v));
            }
        }

        int cols = slices + 1;
        for (int t = 0; t < stacks; t++)
        {
            for (int s = 0; s < slices; s++)
            {
                int i0 = t * cols + s;
                int i1 = i0 + 1;
                int i2 = i0 + cols;
                int i3 = i2 + 1;
                tris.Add(i0); tris.Add(i2); tris.Add(i1);
                tris.Add(i1); tris.Add(i2); tris.Add(i3);
            }
        }

        return Finalize("Sphere", verts, norms, uvs, tris, false);
    }

    /// <summary>Profile is (radius, y). Spins around Y.</summary>
    public static Mesh Lathe(Vector2[] profile, int segments, bool smooth = true)
    {
        segments = Mathf.Max(3, segments);
        int rings = profile.Length;
        var verts = new List<Vector3>(rings * (segments + 1));
        var uvs = new List<Vector2>(rings * (segments + 1));
        var tris = new List<int>();

        for (int i = 0; i < rings; i++)
        {
            float v = (float)i / Mathf.Max(1, rings - 1);
            for (int s = 0; s <= segments; s++)
            {
                float u = (float)s / segments;
                float ang = u * Mathf.PI * 2f;
                float r = profile[i].x;
                verts.Add(new Vector3(Mathf.Cos(ang) * r, profile[i].y, Mathf.Sin(ang) * r));
                uvs.Add(new Vector2(u, v));
            }
        }

        int cols = segments + 1;
        for (int i = 0; i < rings - 1; i++)
        {
            for (int s = 0; s < segments; s++)
            {
                int i0 = i * cols + s;
                int i1 = i0 + 1;
                int i2 = i0 + cols;
                int i3 = i2 + 1;
                tris.Add(i0); tris.Add(i2); tris.Add(i1);
                tris.Add(i1); tris.Add(i2); tris.Add(i3);
            }
        }

        return Finalize("Lathe", verts, null, uvs, tris, true);
    }

    public static Mesh LatheArc(Vector2[] profile, int segments, float startDeg, float endDeg)
    {
        segments = Mathf.Max(3, segments);
        int rings = profile.Length;
        var verts = new List<Vector3>();
        var uvs = new List<Vector2>();
        var tris = new List<int>();
        float start = startDeg * Mathf.Deg2Rad;
        float end = endDeg * Mathf.Deg2Rad;

        for (int i = 0; i < rings; i++)
        {
            float v = (float)i / Mathf.Max(1, rings - 1);
            for (int s = 0; s <= segments; s++)
            {
                float u = (float)s / segments;
                float ang = Mathf.Lerp(start, end, u);
                float r = profile[i].x;
                verts.Add(new Vector3(Mathf.Sin(ang) * r, profile[i].y, Mathf.Cos(ang) * r));
                uvs.Add(new Vector2(u, v));
            }
        }

        int cols = segments + 1;
        for (int i = 0; i < rings - 1; i++)
        {
            for (int s = 0; s < segments; s++)
            {
                int i0 = i * cols + s;
                int i1 = i0 + 1;
                int i2 = i0 + cols;
                int i3 = i2 + 1;
                tris.Add(i0); tris.Add(i2); tris.Add(i1);
                tris.Add(i1); tris.Add(i2); tris.Add(i3);
            }
        }

        // Close the open edges along the forehead / nape seams with a simple strip toward a slightly inset scalp.
        return Finalize("LatheArc", verts, null, uvs, tris, true);
    }

    public static Mesh Sweep(Vector3[] path, float[] radii, int radial, float flattenX = 1f, float flattenZ = 1f)
    {
        int n = path.Length;
        radial = Mathf.Max(3, radial);
        var verts = new List<Vector3>(n * (radial + 1));
        var uvs = new List<Vector2>(n * (radial + 1));
        var tris = new List<int>();

        Vector3 prevT = (path[1] - path[0]).normalized;
        if (prevT.sqrMagnitude < 1e-8f) prevT = Vector3.up;
        Vector3 normal = Vector3.Cross(prevT, Vector3.right);
        if (normal.sqrMagnitude < 1e-6f) normal = Vector3.Cross(prevT, Vector3.forward);
        normal.Normalize();
        Vector3 binormal = Vector3.Cross(prevT, normal).normalized;

        for (int i = 0; i < n; i++)
        {
            Vector3 t;
            if (i == 0) t = (path[1] - path[0]);
            else if (i == n - 1) t = (path[n - 1] - path[n - 2]);
            else t = (path[i + 1] - path[i - 1]);
            if (t.sqrMagnitude < 1e-8f) t = prevT;
            t.Normalize();
            // Parallel transport the frame to keep the lock from twisting.
            Vector3 rotAxis = Vector3.Cross(prevT, t);
            float rotAngle = Mathf.Asin(Mathf.Clamp(rotAxis.magnitude, 0f, 1f));
            if (rotAngle > 1e-5f)
            {
                var rot = Quaternion.AngleAxis(rotAngle * Mathf.Rad2Deg, rotAxis.normalized);
                normal = rot * normal;
                binormal = rot * binormal;
            }
            else
            {
                binormal = Vector3.Cross(t, normal).normalized;
                normal = Vector3.Cross(binormal, t).normalized;
            }
            prevT = t;

            float r = radii[Mathf.Clamp(i, 0, radii.Length - 1)];
            float v = (float)i / Mathf.Max(1, n - 1);
            for (int s = 0; s <= radial; s++)
            {
                float u = (float)s / radial;
                float ang = u * Mathf.PI * 2f;
                Vector3 offset = (normal * Mathf.Cos(ang) * flattenX + binormal * Mathf.Sin(ang) * flattenZ) * r;
                verts.Add(path[i] + offset);
                uvs.Add(new Vector2(u, v));
            }
        }

        int cols = radial + 1;
        for (int i = 0; i < n - 1; i++)
        {
            for (int s = 0; s < radial; s++)
            {
                int i0 = i * cols + s;
                int i1 = i0 + 1;
                int i2 = i0 + cols;
                int i3 = i2 + 1;
                tris.Add(i0); tris.Add(i2); tris.Add(i1);
                tris.Add(i1); tris.Add(i2); tris.Add(i3);
            }
        }

        // Cap the tip if the last radius is nearly zero.
        if (radii[n - 1] <= 0.0005f)
        {
            // already tapered closed enough
        }
        else
        {
            // soft end cap
            int last = (n - 1) * cols;
            int cap = verts.Count;
            verts.Add(path[n - 1]);
            uvs.Add(new Vector2(0.5f, 1f));
            for (int s = 0; s < radial; s++)
            {
                tris.Add(cap); tris.Add(last + s + 1); tris.Add(last + s);
            }
        }

        if (radii[0] > 0.0005f)
        {
            int cap = verts.Count;
            verts.Add(path[0]);
            uvs.Add(new Vector2(0.5f, 0f));
            for (int s = 0; s < radial; s++)
            {
                tris.Add(cap); tris.Add(s); tris.Add(s + 1);
            }
        }

        return Finalize("Sweep", verts, null, uvs, tris, true);
    }

    public static Mesh BezierLock(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float rStart, float rEnd, int along, int radial, float flatten = 0.65f)
    {
        along = Mathf.Max(4, along);
        var path = new Vector3[along + 1];
        var radii = new float[along + 1];
        for (int i = 0; i <= along; i++)
        {
            float t = (float)i / along;
            path[i] = Bezier(p0, p1, p2, p3, t);
            // Slightly fatter in the middle for a fluffy clump.
            float fat = 1f + 0.22f * Mathf.Sin(t * Mathf.PI);
            radii[i] = Mathf.Lerp(rStart, rEnd, t * t) * fat;
        }
        radii[along] = Mathf.Min(radii[along], rEnd);
        return Sweep(path, radii, radial, flatten, 1f);
    }

    public static Vector3 Bezier(Vector3 a, Vector3 b, Vector3 c, Vector3 d, float t)
    {
        float u = 1f - t;
        return u * u * u * a + 3f * u * u * t * b + 3f * u * t * t * c + t * t * t * d;
    }

    public static Mesh Disc(float radius, int segments, bool doubleSided = true)
    {
        segments = Mathf.Max(3, segments);
        var verts = new List<Vector3> { Vector3.zero };
        var uvs = new List<Vector2> { new Vector2(0.5f, 0.5f) };
        var tris = new List<int>();
        for (int i = 0; i <= segments; i++)
        {
            float u = (float)i / segments;
            float ang = u * Mathf.PI * 2f;
            verts.Add(new Vector3(Mathf.Cos(ang) * radius, Mathf.Sin(ang) * radius, 0f));
            uvs.Add(new Vector2(0.5f + Mathf.Cos(ang) * 0.5f, 0.5f + Mathf.Sin(ang) * 0.5f));
        }
        for (int i = 0; i < segments; i++)
        {
            tris.Add(0); tris.Add(i + 1); tris.Add(i + 2);
        }
        if (doubleSided)
        {
            int mid = verts.Count;
            verts.AddRange(verts.GetRange(0, mid));
            uvs.AddRange(uvs.GetRange(0, mid));
            for (int i = 0; i < segments; i++)
            {
                tris.Add(mid); tris.Add(mid + i + 2); tris.Add(mid + i + 1);
            }
        }
        return Finalize("Disc", verts, null, uvs, tris, true);
    }

    public static Mesh PlaneXY(float w, float h, int xSeg, int ySeg)
    {
        xSeg = Mathf.Max(1, xSeg);
        ySeg = Mathf.Max(1, ySeg);
        var verts = new List<Vector3>();
        var uvs = new List<Vector2>();
        var tris = new List<int>();
        for (int y = 0; y <= ySeg; y++)
        {
            float v = (float)y / ySeg;
            for (int x = 0; x <= xSeg; x++)
            {
                float u = (float)x / xSeg;
                verts.Add(new Vector3((u - 0.5f) * w, (v - 0.5f) * h, 0f));
                uvs.Add(new Vector2(u, v));
            }
        }
        int cols = xSeg + 1;
        for (int y = 0; y < ySeg; y++)
        {
            for (int x = 0; x < xSeg; x++)
            {
                int i0 = y * cols + x;
                tris.Add(i0); tris.Add(i0 + cols); tris.Add(i0 + 1);
                tris.Add(i0 + 1); tris.Add(i0 + cols); tris.Add(i0 + cols + 1);
            }
        }
        return Finalize("Plane", verts, null, uvs, tris, true);
    }

    public static Mesh Ground(int res, float size, System.Func<float, float, float> heightFn, System.Func<float, float, Color> colorFn)
    {
        res = Mathf.Max(8, res);
        var verts = new Vector3[(res + 1) * (res + 1)];
        var uvs = new Vector2[verts.Length];
        var colors = new Color[verts.Length];
        var tris = new int[res * res * 6];
        float half = size * 0.5f;
        for (int z = 0; z <= res; z++)
        {
            for (int x = 0; x <= res; x++)
            {
                int i = z * (res + 1) + x;
                float u = (float)x / res;
                float v = (float)z / res;
                float wx = Mathf.Lerp(-half, half, u);
                float wz = Mathf.Lerp(-half, half, v);
                float wy = heightFn != null ? heightFn(wx, wz) : 0f;
                verts[i] = new Vector3(wx, wy, wz);
                uvs[i] = new Vector2(u * (size / 12f), v * (size / 12f));
                colors[i] = colorFn != null ? colorFn(wx, wz) : Color.green;
            }
        }
        int t = 0;
        for (int z = 0; z < res; z++)
        {
            for (int x = 0; x < res; x++)
            {
                int i0 = z * (res + 1) + x;
                int i1 = i0 + 1;
                int i2 = i0 + res + 1;
                int i3 = i2 + 1;
                tris[t++] = i0; tris[t++] = i2; tris[t++] = i1;
                tris[t++] = i1; tris[t++] = i2; tris[t++] = i3;
            }
        }
        var mesh = new Mesh { name = "Ground", indexFormat = verts.Length > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16 };
        mesh.SetVertices(verts);
        mesh.SetUVs(0, uvs);
        mesh.SetColors(colors);
        mesh.SetTriangles(tris, 0);
        mesh.RecalculateBounds();
        mesh.RecalculateNormals();
        mesh.RecalculateTangents();
        return mesh;
    }

    public static Mesh GrassBlade(int segs)
    {
        segs = Mathf.Max(2, segs);
        var verts = new List<Vector3>();
        var uvs = new List<Vector2>();
        var colors = new List<Color>();
        var tris = new List<int>();
        // Crossed cards, tapering to a tip.
        for (int card = 0; card < 2; card++)
        {
            float yaw = card * 90f * Mathf.Deg2Rad;
            var right = new Vector3(Mathf.Cos(yaw), 0f, Mathf.Sin(yaw));
            int baseIndex = verts.Count;
            for (int i = 0; i <= segs; i++)
            {
                float v = (float)i / segs;
                float width = Mathf.Lerp(0.045f, 0.0f, v * v);
                float y = v * 0.42f;
                float bend = v * v * 0.05f;
                var mid = right * 0f + Vector3.up * y + new Vector3(-right.z, 0f, right.x) * bend;
                verts.Add(mid - right * width);
                verts.Add(mid + right * width);
                uvs.Add(new Vector2(0f, v));
                uvs.Add(new Vector2(1f, v));
                var c = Color.Lerp(new Color(0.28f, 0.55f, 0.22f), new Color(0.62f, 0.82f, 0.32f), v);
                colors.Add(c);
                colors.Add(c);
            }
            for (int i = 0; i < segs; i++)
            {
                int i0 = baseIndex + i * 2;
                tris.Add(i0); tris.Add(i0 + 2); tris.Add(i0 + 1);
                tris.Add(i0 + 1); tris.Add(i0 + 2); tris.Add(i0 + 3);
                // backface
                tris.Add(i0); tris.Add(i0 + 1); tris.Add(i0 + 2);
                tris.Add(i0 + 1); tris.Add(i0 + 3); tris.Add(i0 + 2);
            }
        }
        return Finalize("GrassBlade", verts, null, uvs, tris, true, colors);
    }

    public static Mesh Flower(int petals, Color petalColor, float scale)
    {
        var parts = new List<CombineInstance>();
        var stem = Lathe(new[]
        {
            new Vector2(0.008f * scale, 0f),
            new Vector2(0.007f * scale, 0.06f * scale),
            new Vector2(0.006f * scale, 0.12f * scale)
        }, 6);
        parts.Add(new CombineInstance { mesh = stem, transform = Matrix4x4.identity });

        var petal = MakeEllipsoid(new Vector3(0.028f, 0.016f, 0.045f) * scale, 8, 6);
        for (int i = 0; i < petals; i++)
        {
            float ang = i * Mathf.PI * 2f / petals;
            var pos = new Vector3(Mathf.Cos(ang) * 0.02f * scale, 0.125f * scale, Mathf.Sin(ang) * 0.02f * scale);
            var rot = Quaternion.LookRotation(new Vector3(Mathf.Cos(ang), 0.35f, Mathf.Sin(ang)), Vector3.up);
            parts.Add(new CombineInstance { mesh = petal, transform = Matrix4x4.TRS(pos, rot, Vector3.one) });
        }
        var center = MakeSphere(0.018f * scale, 8, 6);
        parts.Add(new CombineInstance
        {
            mesh = center,
            transform = Matrix4x4.TRS(new Vector3(0f, 0.122f * scale, 0f), Quaternion.identity, new Vector3(1f, 0.6f, 1f))
        });
        var mesh = new Mesh { name = "Flower" };
        mesh.CombineMeshes(parts.ToArray(), true, true);
        Recalc(mesh);
        return mesh;
    }

    public static Mesh Combine(params Mesh[] meshes)
    {
        var parts = new CombineInstance[meshes.Length];
        for (int i = 0; i < meshes.Length; i++)
            parts[i] = new CombineInstance { mesh = meshes[i], transform = Matrix4x4.identity };
        var mesh = new Mesh { name = "Combined" };
        mesh.CombineMeshes(parts, true, true);
        Recalc(mesh);
        return mesh;
    }

    static Mesh Finalize(string name, List<Vector3> verts, List<Vector3> norms, List<Vector2> uvs, List<int> tris, bool recalcNormals, List<Color> colors = null)
    {
        var mesh = new Mesh { name = name };
        if (verts.Count > 65000)
            mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        mesh.SetVertices(verts);
        mesh.SetUVs(0, uvs);
        if (colors != null) mesh.SetColors(colors);
        mesh.SetTriangles(tris, 0);
        if (norms != null && norms.Count == verts.Count) mesh.SetNormals(norms);
        Recalc(mesh, recalcNormals || norms == null);
        return mesh;
    }

    public static void Recalc(Mesh mesh, bool normals = true)
    {
        mesh.RecalculateBounds();
        if (normals) mesh.RecalculateNormals();
        mesh.RecalculateTangents();
    }
}
