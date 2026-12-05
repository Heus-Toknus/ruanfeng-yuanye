using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Builds a large, gently rolling grassland with instanced grass, flowers, and a soft wind.
/// </summary>
public class MeadowWorld : MonoBehaviour
{
    public const float Size = 280f;

    Mesh grassMesh;
    Material grassMat;
    Matrix4x4[][] grassBatches;
    int[] grassCounts;
    Texture2D windTex;
    float windTime;

    struct FlowerInstance
    {
        public Matrix4x4 matrix;
        public Color color;
    }

    Mesh[] flowerMeshes;
    Material[] flowerMats;
    List<Matrix4x4>[] flowerBatches;

    public static MeadowWorld Create(Transform parent)
    {
        var go = new GameObject("软风原野");
        if (parent) go.transform.SetParent(parent, false);
        var world = go.AddComponent<MeadowWorld>();
        world.Build();
        return world;
    }

    public static float HeightAt(float x, float z)
    {
        float h = 0f;
        h += Mathf.PerlinNoise(x * 0.008f + 12.3f, z * 0.008f + 4.7f) * 3.2f;
        h += Mathf.PerlinNoise(x * 0.025f + 3.1f, z * 0.025f + 9.9f) * 0.85f;
        h += Mathf.PerlinNoise(x * 0.07f, z * 0.07f) * 0.18f;
        h -= 1.6f;
        return h;
    }

    public void Build()
    {
        BuildSkyAndLight();
        BuildGround();
        BuildGrass();
        BuildFlowers();
        BuildHorizon();
    }

    void BuildSkyAndLight()
    {
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.62f, 0.78f, 0.95f);
        RenderSettings.ambientEquatorColor = new Color(0.72f, 0.82f, 0.62f);
        RenderSettings.ambientGroundColor = new Color(0.40f, 0.38f, 0.22f);
        RenderSettings.ambientIntensity = 1f;
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = new Color(0.78f, 0.88f, 0.95f);
        RenderSettings.fogDensity = 0.0065f;

        var sky = new Material(Shader.Find("Skybox/Procedural"));
        if (sky.shader != null && sky.shader.name.Contains("Skybox"))
        {
            if (sky.HasProperty("_SunSize")) sky.SetFloat("_SunSize", 0.04f);
            if (sky.HasProperty("_AtmosphereThickness")) sky.SetFloat("_AtmosphereThickness", 0.95f);
            if (sky.HasProperty("_SkyTint")) sky.SetColor("_SkyTint", new Color(0.45f, 0.65f, 0.95f));
            if (sky.HasProperty("_GroundColor")) sky.SetColor("_GroundColor", new Color(0.35f, 0.45f, 0.22f));
            if (sky.HasProperty("_Exposure")) sky.SetFloat("_Exposure", 1.15f);
            RenderSettings.skybox = sky;
            DynamicGI.UpdateEnvironment();
        }

        // Replace / create the main sun.
        var sunGo = GameObject.Find("Directional Light");
        if (sunGo == null) sunGo = new GameObject("Sun");
        sunGo.name = "Sun";
        var sun = sunGo.GetComponent<Light>() ?? sunGo.AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.color = new Color(1f, 0.95f, 0.86f);
        sun.intensity = 1.15f;
        sun.shadows = LightShadows.Soft;
        sun.shadowStrength = 0.72f;
        sun.shadowBias = 0.05f;
        sunGo.transform.rotation = Quaternion.Euler(42f, 140f, 0f);
        RenderSettings.sun = sun;
    }

    void BuildGround()
    {
        var groundTex = PaintGroundTexture();
        var shader = Shader.Find("Ruanye/Ground") ?? Shader.Find("Legacy Shaders/Diffuse") ?? Shader.Find("Standard");
        var mat = new Material(shader);
        mat.mainTexture = groundTex;
        if (mat.HasProperty("_Color")) mat.SetColor("_Color", Color.white);

        var mesh = MeshFactory.Ground(180, Size, HeightAt, (x, z) =>
        {
            float n = Mathf.PerlinNoise(x * 0.04f, z * 0.04f);
            var a = new Color(0.40f, 0.62f, 0.28f);
            var b = new Color(0.55f, 0.74f, 0.32f);
            var dry = new Color(0.62f, 0.64f, 0.32f);
            var c = Color.Lerp(a, b, n);
            float dryMix = Mathf.PerlinNoise(x * 0.015f + 20f, z * 0.015f);
            if (dryMix > 0.7f) c = Color.Lerp(c, dry, (dryMix - 0.7f) * 2f);
            return c;
        });

        var go = new GameObject("Ground");
        go.transform.SetParent(transform, false);
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        var mr = go.AddComponent<MeshRenderer>();
        mr.sharedMaterial = mat;
        mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        mr.receiveShadows = true;
        var col = go.AddComponent<MeshCollider>();
        col.sharedMesh = mesh;
        go.layer = 0;
    }

    void BuildGrass()
    {
        grassMesh = MeshFactory.GrassBlade(5);
        var shader = Shader.Find("Ruanye/Grass") ?? Shader.Find("Sprites/Default") ?? Shader.Find("Standard");
        grassMat = new Material(shader);
        if (grassMat.HasProperty("_Color")) grassMat.SetColor("_Color", new Color(0.48f, 0.72f, 0.28f, 1f));
        grassMat.enableInstancing = true;

        // Scatter a large field of grass, batched for DrawMeshInstanced (1023 per call).
        const int count = 18000;
        var matrices = new List<Matrix4x4>(count);
        var rng = new System.Random(19436);
        float half = Size * 0.5f - 2f;
        for (int i = 0; i < count; i++)
        {
            float x = (float)(rng.NextDouble() * 2.0 - 1.0) * half;
            float z = (float)(rng.NextDouble() * 2.0 - 1.0) * half;
            // Slightly denser near the origin, still covering the whole meadow.
            if (rng.NextDouble() < 0.35)
            {
                x *= 0.45f;
                z *= 0.45f;
            }
            float y = HeightAt(x, z);
            float yaw = (float)rng.NextDouble() * 360f;
            float s = 0.85f + (float)rng.NextDouble() * 0.7f;
            matrices.Add(Matrix4x4.TRS(new Vector3(x, y, z), Quaternion.Euler(0f, yaw, 0f), new Vector3(s, s, s)));
        }

        int batches = (matrices.Count + 1022) / 1023;
        grassBatches = new Matrix4x4[batches][];
        grassCounts = new int[batches];
        for (int b = 0; b < batches; b++)
        {
            int start = b * 1023;
            int n = Mathf.Min(1023, matrices.Count - start);
            grassBatches[b] = new Matrix4x4[1023];
            for (int i = 0; i < n; i++) grassBatches[b][i] = matrices[start + i];
            grassCounts[b] = n;
        }
    }

    void BuildFlowers()
    {
        var palettes = new[]
        {
            new Color(1f, 0.95f, 0.75f),
            new Color(1f, 0.85f, 0.88f),
            new Color(0.85f, 0.90f, 1f),
            new Color(1f, 0.78f, 0.45f),
            new Color(0.90f, 0.75f, 1f)
        };
        flowerMeshes = new Mesh[palettes.Length];
        flowerMats = new Material[palettes.Length];
        flowerBatches = new List<Matrix4x4>[palettes.Length];
        var shader = Shader.Find("Ruanye/Toon") ?? Shader.Find("Legacy Shaders/Diffuse") ?? Shader.Find("Standard");
        for (int i = 0; i < palettes.Length; i++)
        {
            flowerMeshes[i] = MeshFactory.Flower(6, palettes[i], 1f);
            flowerMats[i] = new Material(shader);
            if (flowerMats[i].HasProperty("_Color")) flowerMats[i].SetColor("_Color", palettes[i]);
            if (flowerMats[i].HasProperty("_ShadowColor")) flowerMats[i].SetColor("_ShadowColor", palettes[i] * 0.65f);
            if (flowerMats[i].HasProperty("_OutlineWidth")) flowerMats[i].SetFloat("_OutlineWidth", 0.002f);
            flowerMats[i].enableInstancing = true;
            flowerBatches[i] = new List<Matrix4x4>();
        }

        var rng = new System.Random(7);
        float half = Size * 0.5f - 4f;
        int total = 700;
        for (int i = 0; i < total; i++)
        {
            float x = (float)(rng.NextDouble() * 2.0 - 1.0) * half;
            float z = (float)(rng.NextDouble() * 2.0 - 1.0) * half;
            float y = HeightAt(x, z);
            int k = rng.Next(palettes.Length);
            float s = 0.8f + (float)rng.NextDouble() * 0.7f;
            flowerBatches[k].Add(Matrix4x4.TRS(new Vector3(x, y, z), Quaternion.Euler(0f, (float)rng.NextDouble() * 360f, 0f), Vector3.one * s));
        }
    }

    void BuildHorizon()
    {
        // Soft distant hills so the meadow does not end in a hard edge.
        var shader = Shader.Find("Ruanye/Ground") ?? Shader.Find("Legacy Shaders/Diffuse") ?? Shader.Find("Standard");
        var mat = new Material(shader);
        if (mat.HasProperty("_Color")) mat.SetColor("_Color", new Color(0.50f, 0.68f, 0.38f));
        var ring = MeshFactory.Lathe(new[]
        {
            new Vector2(Size * 0.48f, -2f),
            new Vector2(Size * 0.52f, 1.5f),
            new Vector2(Size * 0.62f, 6f),
            new Vector2(Size * 0.78f, 4f),
            new Vector2(Size * 0.95f, -4f)
        }, 64);
        var go = new GameObject("HorizonHills");
        go.transform.SetParent(transform, false);
        go.AddComponent<MeshFilter>().sharedMesh = ring;
        var mr = go.AddComponent<MeshRenderer>();
        mr.sharedMaterial = mat;
        mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
    }

    static Texture2D PaintGroundTexture()
    {
        const int s = 512;
        var tex = new Texture2D(s, s, TextureFormat.RGBA32, true);
        tex.wrapMode = TextureWrapMode.Repeat;
        tex.filterMode = FilterMode.Bilinear;
        for (int y = 0; y < s; y++)
        {
            for (int x = 0; x < s; x++)
            {
                float n = Mathf.PerlinNoise(x * 0.06f, y * 0.06f);
                float n2 = Mathf.PerlinNoise(x * 0.19f + 8f, y * 0.19f);
                var a = new Color(0.36f, 0.56f, 0.24f);
                var b = new Color(0.58f, 0.74f, 0.32f);
                var c = Color.Lerp(a, b, n);
                c = Color.Lerp(c, new Color(0.30f, 0.46f, 0.20f), n2 * 0.35f);
                tex.SetPixel(x, y, c);
            }
        }
        tex.Apply(true, false);
        tex.name = "MeadowGround";
        return tex;
    }

    void Update()
    {
        windTime += Time.deltaTime;
        if (grassMat && grassMat.HasProperty("_WindTime"))
            grassMat.SetFloat("_WindTime", windTime);
        if (grassMat && grassMat.HasProperty("_WindAmp"))
            grassMat.SetFloat("_WindAmp", 0.12f);
    }

    void LateUpdate()
    {
        if (grassMesh != null && grassMat != null && grassBatches != null)
        {
            for (int i = 0; i < grassBatches.Length; i++)
                Graphics.DrawMeshInstanced(grassMesh, 0, grassMat, grassBatches[i], grassCounts[i]);
        }
        if (flowerMeshes != null)
        {
            for (int i = 0; i < flowerMeshes.Length; i++)
            {
                var list = flowerBatches[i];
                if (list.Count == 0) continue;
                // Lists are smaller than 1023.
                Graphics.DrawMeshInstanced(flowerMeshes[i], 0, flowerMats[i], list);
            }
        }
    }
}
