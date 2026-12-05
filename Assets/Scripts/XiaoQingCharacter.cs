using UnityEngine;

/// <summary>
/// Builds and animates 小晴: a three-heads-tall chibi with silver-white hair,
/// a loose one-piece blue sweater, and a cream flared skirt.
/// </summary>
public class XiaoQingCharacter : MonoBehaviour
{
    public const float Height = 1.30f;

    Transform hip;
    Transform torso;
    Transform skirt;
    Transform head;
    Transform leftArm, rightArm;
    Transform leftLeg, rightLeg;
    Transform leftHand, rightHand;

    float walkPhase;
    float breathePhase;
    float skirtSway;
    Vector3 lastPos;
    float visualYaw;

    public static XiaoQingCharacter Create(Transform parent, Vector3 position)
    {
        var root = new GameObject("小晴");
        if (parent) root.transform.SetParent(parent, false);
        root.transform.position = position;
        var comp = root.AddComponent<XiaoQingCharacter>();
        comp.Build();
        return comp;
    }

    public void Build()
    {
        lastPos = transform.position;
        visualYaw = transform.eulerAngles.y;

        var skin = ToonMat(new Color(0.98f, 0.82f, 0.74f), new Color(0.90f, 0.64f, 0.60f), 0.05f, 0.006f);
        var sweater = ToonMat(new Color(0.45f, 0.68f, 0.90f), new Color(0.30f, 0.48f, 0.72f), 0.08f, 0.007f);
        var skirtMat = ToonMat(new Color(0.96f, 0.90f, 0.76f), new Color(0.82f, 0.72f, 0.58f), 0.12f, 0.007f);
        var hairMat = ToonMat(new Color(0.93f, 0.95f, 0.98f), new Color(0.70f, 0.76f, 0.86f), 0.28f, 0.0065f);
        var hairDark = ToonMat(new Color(0.82f, 0.86f, 0.93f), new Color(0.58f, 0.64f, 0.76f), 0.18f, 0.006f);
        var shoeMat = ToonMat(new Color(0.95f, 0.95f, 0.97f), new Color(0.72f, 0.74f, 0.80f), 0.2f, 0.006f);
        var sockMat = ToonMat(new Color(0.97f, 0.94f, 0.88f), new Color(0.82f, 0.78f, 0.72f), 0.05f, 0.005f);
        var browMat = ToonMat(new Color(0.72f, 0.76f, 0.84f), new Color(0.55f, 0.58f, 0.66f), 0.02f, 0.003f);
        var lipMat = UnlitMat(new Color(0.90f, 0.52f, 0.56f, 1f), false);
        var blushMat = UnlitMat(new Color(1f, 0.55f, 0.62f, 0.28f), true);
        var whiteMat = UnlitMat(Color.white, false);
        var irisMat = UnlitMat(new Color(0.40f, 0.66f, 0.88f, 1f), false);
        var irisDark = UnlitMat(new Color(0.22f, 0.38f, 0.58f, 1f), false);
        var pupilMat = UnlitMat(new Color(0.10f, 0.14f, 0.20f, 1f), false);
        var highlightMat = UnlitMat(new Color(1f, 1f, 1f, 0.95f), true);

        hip = Node("Hip", transform, new Vector3(0f, 0.38f, 0f));

        // ---- Legs (short chibi legs) ----
        leftLeg = BuildLeg("LeftLeg", hip, new Vector3(-0.07f, -0.02f, 0f), sockMat, shoeMat, skin);
        rightLeg = BuildLeg("RightLeg", hip, new Vector3(0.07f, -0.02f, 0f), sockMat, shoeMat, skin);

        // ---- Skirt, flared with soft folds ----
        skirt = Node("Skirt", hip, new Vector3(0f, -0.02f, 0f));
        var skirtProfile = new Vector2[10];
        for (int i = 0; i < skirtProfile.Length; i++)
        {
            float t = i / (skirtProfile.Length - 1f);
            float y = Mathf.Lerp(0.02f, -0.20f, t);
            float flare = Mathf.SmoothStep(0f, 1f, t);
            float r = Mathf.Lerp(0.155f, 0.275f, flare * flare * 0.35f + flare * 0.65f);
            // wrinkle the silhouette a little; the real folds are added as waves later
            skirtProfile[i] = new Vector2(r, y);
        }
        var skirtMesh = BuildSkirt(skirtProfile, 48, 6, 0.018f);
        ChildMesh("SkirtMesh", skirt, Vector3.zero, Quaternion.identity, skirtMesh, skirtMat);

        // ---- Sweater torso + collar (one garment body) ----
        torso = Node("Torso", hip, Vector3.zero);
        var sweaterProfile = new[]
        {
            new Vector2(0.195f, 0.00f), // hem, slightly loose over the skirt waist
            new Vector2(0.210f, 0.05f),
            new Vector2(0.218f, 0.12f),
            new Vector2(0.215f, 0.20f),
            new Vector2(0.208f, 0.28f),
            new Vector2(0.200f, 0.34f), // chest
            new Vector2(0.175f, 0.38f), // shoulder slope
            new Vector2(0.118f, 0.405f),
            new Vector2(0.100f, 0.42f), // neck opening
            new Vector2(0.112f, 0.445f), // collar roll
            new Vector2(0.108f, 0.465f),
            new Vector2(0.090f, 0.472f)  // collar lip
        };
        ChildMesh("SweaterBody", torso, Vector3.zero, Quaternion.identity, MeshFactory.Lathe(sweaterProfile, 28), sweater);

        // Soft collar shadow ring so the collar reads as a real neckline, same material.
        var collarShade = MeshFactory.Lathe(new[]
        {
            new Vector2(0.095f, 0.418f),
            new Vector2(0.104f, 0.430f),
            new Vector2(0.100f, 0.448f)
        }, 24);
        var collarMat = ToonMat(new Color(0.40f, 0.62f, 0.84f), new Color(0.28f, 0.44f, 0.68f), 0.06f, 0.004f);
        ChildMesh("CollarInner", torso, Vector3.zero, Quaternion.identity, collarShade, collarMat);

        // ---- Arms / sleeves, starting at the shoulder hole and running to the cuff ----
        leftArm = BuildSleeve("LeftArm", torso, new Vector3(-0.165f, 0.36f, 0f), -1, sweater, skin);
        rightArm = BuildSleeve("RightArm", torso, new Vector3(0.165f, 0.36f, 0f), 1, sweater, skin);

        // ---- Neck + head ----
        var neck = Node("Neck", torso, new Vector3(0f, 0.45f, 0f));
        ChildMesh("NeckMesh", neck, new Vector3(0f, 0.02f, 0f), Quaternion.identity,
            MeshFactory.Lathe(new[]
            {
                new Vector2(0.055f, 0.00f),
                new Vector2(0.052f, 0.04f),
                new Vector2(0.058f, 0.07f)
            }, 16), skin);

        head = Node("Head", neck, new Vector3(0f, 0.07f + 0.22f, 0f));
        var headMesh = MeshFactory.MakeEllipsoid(new Vector3(0.215f, 0.220f, 0.205f), 32, 24);
        var headTex = PaintFaceTexture();
        var headMat = ToonMat(Color.white, new Color(0.92f, 0.70f, 0.66f), 0.05f, 0.006f);
        headMat.mainTexture = headTex;
        ChildMesh("HeadMesh", head, Vector3.zero, Quaternion.identity, headMesh, headMat);

        BuildFace(head, skin, browMat, lipMat, blushMat, whiteMat, irisMat, irisDark, pupilMat, highlightMat);
        BuildHair(head, hairMat, hairDark);

        // A very light ambient bounce on the character so she reads clearly in daylight.
        var bounce = head.gameObject.AddComponent<Light>();
        bounce.type = LightType.Point;
        bounce.color = new Color(1f, 0.95f, 0.92f);
        bounce.intensity = 0.15f;
        bounce.range = 2.4f;
        bounce.shadows = LightShadows.None;
    }

    Transform BuildLeg(string name, Transform parent, Vector3 localPos, Material sock, Material shoe, Material skin)
    {
        var leg = Node(name, parent, localPos);
        // Thigh under the skirt
        ChildMesh("Thigh", leg, new Vector3(0f, -0.08f, 0f), Quaternion.identity,
            MeshFactory.Lathe(new[]
            {
                new Vector2(0.055f, 0.04f),
                new Vector2(0.060f, -0.02f),
                new Vector2(0.052f, -0.10f)
            }, 16), skin);
        // Sock / calf
        ChildMesh("Calf", leg, Vector3.zero, Quaternion.identity,
            MeshFactory.Lathe(new[]
            {
                new Vector2(0.048f, -0.10f),
                new Vector2(0.046f, -0.18f),
                new Vector2(0.038f, -0.26f),
                new Vector2(0.034f, -0.32f)
            }, 16), sock);
        // Rounded little shoe
        ChildMesh("Shoe", leg, new Vector3(0f, -0.345f, 0.02f), Quaternion.identity,
            MeshFactory.MakeEllipsoid(new Vector3(0.045f, 0.028f, 0.070f), 16, 12), shoe);
        return leg;
    }

    Transform BuildSleeve(string name, Transform parent, Vector3 shoulder, int side, Material sweater, Material skin)
    {
        // Side: -1 left, +1 right. Sleeve is a continuous tube from the armhole to the cuff.
        var arm = Node(name, parent, shoulder);
        // A small shoulder cap that sits flush on the sweater armhole so the sleeve
        // never looks like a disconnected capsule floating beside the body.
        var cap = MeshFactory.Lathe(new[]
        {
            new Vector2(0.072f, 0.02f),
            new Vector2(0.078f, 0.00f),
            new Vector2(0.074f, -0.04f)
        }, 16);
        var capGo = ChildMesh("ShoulderCap", arm, Vector3.zero, Quaternion.Euler(0f, 0f, side * 8f), cap, sweater);
        capGo.transform.localRotation = Quaternion.Euler(0f, 0f, side * 18f);

        // Upper sleeve, slightly puffy
        var upper = MeshFactory.Lathe(new[]
        {
            new Vector2(0.074f, 0.00f),
            new Vector2(0.078f, -0.06f),
            new Vector2(0.072f, -0.14f),
            new Vector2(0.062f, -0.20f)
        }, 18);
        ChildMesh("UpperSleeve", arm, Vector3.zero, Quaternion.Euler(0f, 0f, side * 8f), upper, sweater);

        var forearm = Node("Forearm", arm, new Vector3(side * 0.02f, -0.20f, 0f));
        var lower = MeshFactory.Lathe(new[]
        {
            new Vector2(0.060f, 0.01f),
            new Vector2(0.058f, -0.08f),
            new Vector2(0.050f, -0.14f),
            new Vector2(0.048f, -0.16f), // cuff rib
            new Vector2(0.054f, -0.17f),
            new Vector2(0.046f, -0.185f)
        }, 16);
        ChildMesh("LowerSleeve", forearm, Vector3.zero, Quaternion.identity, lower, sweater);

        var hand = Node("Hand", forearm, new Vector3(0f, -0.205f, 0f));
        ChildMesh("Palm", hand, Vector3.zero, Quaternion.identity,
            MeshFactory.MakeEllipsoid(new Vector3(0.036f, 0.040f, 0.028f), 14, 12), skin);
        // Small rounded fingers, kept simple so they stay chibi
        for (int i = 0; i < 4; i++)
        {
            float x = (i - 1.5f) * 0.016f;
            ChildMesh("Finger" + i, hand, new Vector3(x, -0.038f, 0.004f), Quaternion.identity,
                MeshFactory.MakeEllipsoid(new Vector3(0.008f, 0.018f, 0.010f), 8, 8), skin);
        }
        ChildMesh("Thumb", hand, new Vector3(side * 0.028f, -0.01f, 0.016f), Quaternion.Euler(0f, side * -25f, side * 18f),
            MeshFactory.MakeEllipsoid(new Vector3(0.010f, 0.016f, 0.010f), 8, 8), skin);

        if (side < 0) leftHand = hand; else rightHand = hand;
        return arm;
    }

    void BuildFace(Transform head, Material skin, Material browMat, Material lipMat, Material blushMat,
        Material whiteMat, Material irisMat, Material irisDark, Material pupilMat, Material highlightMat)
    {
        // Eyes sit on the front of the head, large but leaving room for bangs above.
        BuildEye(head, new Vector3(-0.072f, 0.015f, 0.175f), 1f, whiteMat, irisMat, irisDark, pupilMat, highlightMat);
        BuildEye(head, new Vector3(0.072f, 0.015f, 0.175f), -1f, whiteMat, irisMat, irisDark, pupilMat, highlightMat);

        // Soft brows, slightly arched, silver to match the hair.
        var brow = MeshFactory.MakeEllipsoid(new Vector3(0.042f, 0.008f, 0.010f), 12, 8);
        var lb = ChildMesh("LeftBrow", head, new Vector3(-0.072f, 0.075f, 0.168f), Quaternion.Euler(0f, 8f, 12f), brow, browMat);
        var rb = ChildMesh("RightBrow", head, new Vector3(0.072f, 0.075f, 0.168f), Quaternion.Euler(0f, -8f, -12f), brow, browMat);

        // Small smiling mouth — a thin curved lip mesh, not a torus.
        var mouth = BuildSmile(0.028f, 0.010f, 8);
        ChildMesh("Mouth", head, new Vector3(0f, -0.062f, 0.188f), Quaternion.Euler(-10f, 0f, 0f), mouth, lipMat);

        // Blush as soft transparent ovals on the cheeks, clearly beside the eyes.
        var blush = MeshFactory.MakeEllipsoid(new Vector3(0.045f, 0.026f, 0.012f), 12, 8);
        ChildMesh("BlushL", head, new Vector3(-0.115f, -0.02f, 0.155f), Quaternion.Euler(0f, 22f, 0f), blush, blushMat);
        ChildMesh("BlushR", head, new Vector3(0.115f, -0.02f, 0.155f), Quaternion.Euler(0f, -22f, 0f), blush, blushMat);

        // Tiny rounded nose hint
        ChildMesh("Nose", head, new Vector3(0f, -0.02f, 0.200f), Quaternion.identity,
            MeshFactory.MakeEllipsoid(new Vector3(0.012f, 0.010f, 0.010f), 10, 8), skin);
    }

    void BuildEye(Transform head, Vector3 pos, float flip, Material whiteMat, Material irisMat, Material irisDark, Material pupilMat, Material highlightMat)
    {
        var eye = Node(flip > 0 ? "RightEye" : "LeftEye", head, pos);
        // White, slightly flattened and tilted toward the camera.
        ChildMesh("White", eye, Vector3.zero, Quaternion.Euler(-6f, flip * 8f, 0f),
            MeshFactory.MakeEllipsoid(new Vector3(0.042f, 0.048f, 0.016f), 18, 14), whiteMat);

        var iris = ChildMesh("Iris", eye, new Vector3(0f, -0.004f, 0.012f), Quaternion.identity,
            MeshFactory.Disc(0.024f, 20, true), irisMat);
        iris.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);

        ChildMesh("IrisShade", eye, new Vector3(0f, -0.008f, 0.013f), Quaternion.identity,
            MeshFactory.Disc(0.016f, 16, true), irisDark);
        ChildMesh("Pupil", eye, new Vector3(0f, -0.006f, 0.0145f), Quaternion.identity,
            MeshFactory.Disc(0.009f, 14, true), pupilMat);

        // Two highlights: a big one upper-left and a tiny one lower-right.
        ChildMesh("HighlightMain", eye, new Vector3(-0.008f * flip, 0.010f, 0.016f), Quaternion.identity,
            MeshFactory.MakeSphere(0.0075f, 10, 8), highlightMat);
        ChildMesh("HighlightTiny", eye, new Vector3(0.008f * flip, -0.008f, 0.016f), Quaternion.identity,
            MeshFactory.MakeSphere(0.0035f, 8, 6), highlightMat);

        // Upper lash / eyelid, a dark thin lid so the eye reads clearly.
        var lashMat = UnlitMat(new Color(0.18f, 0.16f, 0.22f, 1f), false);
        var lid = MeshFactory.MakeEllipsoid(new Vector3(0.044f, 0.014f, 0.012f), 14, 8);
        ChildMesh("Lash", eye, new Vector3(0f, 0.030f, 0.006f), Quaternion.Euler(8f, flip * 6f, 0f), lid, lashMat);
    }

    void BuildHair(Transform head, Material hairMat, Material hairDark)
    {
        var hair = Node("Hair", head, Vector3.zero);

        // Back-and-top cap, open at the face so bangs can frame it instead of a helmet covering the eyes.
        // Profile is radius from the Y axis, following the skull plus a fluffy offset.
        var capProfile = new[]
        {
            new Vector2(0.08f, 0.05f),   // nape, just above the collar
            new Vector2(0.16f, 0.00f),
            new Vector2(0.22f, 0.06f),
            new Vector2(0.245f, 0.14f),
            new Vector2(0.250f, 0.22f),  // top sides
            new Vector2(0.230f, 0.28f),
            new Vector2(0.150f, 0.32f),
            new Vector2(0.02f, 0.335f)   // crown
        };
        // Open a front window of about 100 degrees so the face stays visible.
        var cap = MeshFactory.LatheArc(capProfile, 22, 50f, 310f);
        ChildMesh("HairCap", hair, new Vector3(0f, -0.02f, -0.01f), Quaternion.identity, cap, hairMat);

        // Extra back volume so the short bob feels fluffy, not plastered to the skull.
        var back = MeshFactory.LatheArc(new[]
        {
            new Vector2(0.10f, 0.02f),
            new Vector2(0.20f, -0.02f),
            new Vector2(0.24f, 0.06f),
            new Vector2(0.22f, 0.16f)
        }, 16, 70f, 290f);
        ChildMesh("HairBack", hair, new Vector3(0f, -0.04f, -0.03f), Quaternion.identity, back, hairDark);

        // Bangs: several tapered locks from the hairline, ending above the brows, with a clear gap at the middle.
        AddLock(hair, hairMat, "BangL1",
            new Vector3(-0.02f, 0.22f, 0.12f), new Vector3(-0.05f, 0.18f, 0.20f),
            new Vector3(-0.08f, 0.12f, 0.21f), new Vector3(-0.10f, 0.07f, 0.20f),
            0.045f, 0.012f, 0.55f);
        AddLock(hair, hairMat, "BangL2",
            new Vector3(-0.06f, 0.23f, 0.08f), new Vector3(-0.12f, 0.18f, 0.16f),
            new Vector3(-0.15f, 0.10f, 0.18f), new Vector3(-0.14f, 0.05f, 0.17f),
            0.040f, 0.010f, 0.6f);
        AddLock(hair, hairMat, "BangR1",
            new Vector3(0.02f, 0.22f, 0.12f), new Vector3(0.05f, 0.18f, 0.20f),
            new Vector3(0.08f, 0.12f, 0.21f), new Vector3(0.10f, 0.07f, 0.20f),
            0.045f, 0.012f, 0.55f);
        AddLock(hair, hairMat, "BangR2",
            new Vector3(0.06f, 0.23f, 0.08f), new Vector3(0.12f, 0.18f, 0.16f),
            new Vector3(0.15f, 0.10f, 0.18f), new Vector3(0.14f, 0.05f, 0.17f),
            0.040f, 0.010f, 0.6f);
        // A short center wisp, kept high so the forehead and eyes stay open.
        AddLock(hair, hairMat, "BangMid",
            new Vector3(0f, 0.24f, 0.10f), new Vector3(0.01f, 0.20f, 0.18f),
            new Vector3(0.02f, 0.16f, 0.20f), new Vector3(0.015f, 0.12f, 0.19f),
            0.028f, 0.008f, 0.5f);

        // Side locks that frame the face and end near the jaw, swept slightly back.
        AddLock(hair, hairMat, "SideL",
            new Vector3(-0.16f, 0.16f, 0.08f), new Vector3(-0.22f, 0.08f, 0.10f),
            new Vector3(-0.23f, -0.04f, 0.08f), new Vector3(-0.20f, -0.14f, 0.04f),
            0.048f, 0.016f, 0.7f);
        AddLock(hair, hairMat, "SideR",
            new Vector3(0.16f, 0.16f, 0.08f), new Vector3(0.22f, 0.08f, 0.10f),
            new Vector3(0.23f, -0.04f, 0.08f), new Vector3(0.20f, -0.14f, 0.04f),
            0.048f, 0.016f, 0.7f);

        // Two shorter temple wisps
        AddLock(hair, hairDark, "TempleL",
            new Vector3(-0.18f, 0.10f, 0.12f), new Vector3(-0.20f, 0.02f, 0.13f),
            new Vector3(-0.19f, -0.04f, 0.10f), new Vector3(-0.17f, -0.08f, 0.06f),
            0.028f, 0.008f, 0.6f);
        AddLock(hair, hairDark, "TempleR",
            new Vector3(0.18f, 0.10f, 0.12f), new Vector3(0.20f, 0.02f, 0.13f),
            new Vector3(0.19f, -0.04f, 0.10f), new Vector3(0.17f, -0.08f, 0.06f),
            0.028f, 0.008f, 0.6f);

        // Nape tufts so the short bob has a finished edge above the collar.
        AddLock(hair, hairDark, "Nape1",
            new Vector3(-0.08f, 0.00f, -0.16f), new Vector3(-0.10f, -0.06f, -0.18f),
            new Vector3(-0.09f, -0.12f, -0.16f), new Vector3(-0.07f, -0.16f, -0.12f),
            0.04f, 0.012f, 0.8f);
        AddLock(hair, hairDark, "Nape2",
            new Vector3(0.08f, 0.00f, -0.16f), new Vector3(0.10f, -0.06f, -0.18f),
            new Vector3(0.09f, -0.12f, -0.16f), new Vector3(0.07f, -0.16f, -0.12f),
            0.04f, 0.012f, 0.8f);
        AddLock(hair, hairMat, "NapeMid",
            new Vector3(0f, 0.02f, -0.18f), new Vector3(0f, -0.06f, -0.20f),
            new Vector3(0f, -0.12f, -0.18f), new Vector3(0f, -0.17f, -0.14f),
            0.05f, 0.014f, 0.85f);
    }

    void AddLock(Transform parent, Material mat, string name, Vector3 a, Vector3 b, Vector3 c, Vector3 d, float r0, float r1, float flatten)
    {
        var mesh = MeshFactory.BezierLock(a, b, c, d, r0, r1, 12, 10, flatten);
        ChildMesh(name, parent, Vector3.zero, Quaternion.identity, mesh, mat);
    }

    static Mesh BuildSkirt(Vector2[] profile, int segs, int folds, float foldDepth)
    {
        // Lathe, then push vertices in and out to form fabric folds.
        var mesh = MeshFactory.Lathe(profile, segs);
        var verts = mesh.vertices;
        for (int i = 0; i < verts.Length; i++)
        {
            var v = verts[i];
            float ang = Mathf.Atan2(v.z, v.x);
            float heightT = Mathf.InverseLerp(profile[0].y, profile[profile.Length - 1].y, v.y);
            float wave = Mathf.Cos(ang * folds);
            float amount = foldDepth * heightT;
            var radial = new Vector3(v.x, 0f, v.z);
            if (radial.sqrMagnitude > 1e-8f)
            {
                radial.Normalize();
                v += radial * wave * amount;
            }
            verts[i] = v;
        }
        mesh.vertices = verts;
        MeshFactory.Recalc(mesh);
        return mesh;
    }

    static Mesh BuildSmile(float width, float thickness, int segs)
    {
        var path = new Vector3[segs + 1];
        var radii = new float[segs + 1];
        for (int i = 0; i <= segs; i++)
        {
            float t = i / (float)segs;
            float x = Mathf.Lerp(-width, width, t);
            float y = -0.35f * thickness * (1f - (x / width) * (x / width)); // slight smile curve
            path[i] = new Vector3(x, y, 0f);
            radii[i] = thickness * (0.55f + 0.45f * Mathf.Sin(t * Mathf.PI));
        }
        return MeshFactory.Sweep(path, radii, 8, 1f, 0.7f);
    }

    static Texture2D PaintFaceTexture()
    {
        const int s = 256;
        var tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;
        var skin = new Color(0.98f, 0.82f, 0.74f);
        var cheek = new Color(1f, 0.72f, 0.72f);
        for (int y = 0; y < s; y++)
        {
            float v = y / (s - 1f);
            for (int x = 0; x < s; x++)
            {
                float u = x / (s - 1f);
                var c = skin;
                // Gentle ambient occlusion near the neck and sides.
                float ao = Mathf.SmoothStep(0.15f, 0.45f, v);
                c *= Mathf.Lerp(0.92f, 1f, ao);
                // Blush pools, left and right of center (u=0.5 is the face).
                float bl = Mathf.Exp(-((u - 0.32f) * (u - 0.32f) * 80f + (v - 0.46f) * (v - 0.46f) * 140f));
                float br = Mathf.Exp(-((u - 0.68f) * (u - 0.68f) * 80f + (v - 0.46f) * (v - 0.46f) * 140f));
                c = Color.Lerp(c, cheek, 0.28f * (bl + br));
                tex.SetPixel(x, y, c);
            }
        }
        tex.Apply(false, false);
        tex.name = "XiaoQingFace";
        return tex;
    }

    public void Animate(Vector3 worldVelocity, bool grounded, bool jumping, float dt)
    {
        float planar = new Vector3(worldVelocity.x, 0f, worldVelocity.z).magnitude;
        if (planar > 0.15f)
        {
            float targetYaw = Mathf.Atan2(worldVelocity.x, worldVelocity.z) * Mathf.Rad2Deg;
            visualYaw = Mathf.LerpAngle(visualYaw, targetYaw, 1f - Mathf.Exp(-10f * dt));
        }
        // Keep the visual facing the move direction; the parent may also be rotated by the controller.
        // We only bob limbs here.

        bool moving = planar > 0.2f && grounded;
        float cadence = jumping || !grounded ? 0f : (planar > 5f ? 9.5f : 7.2f);
        if (moving) walkPhase += dt * cadence;
        else walkPhase = Mathf.Lerp(walkPhase, Mathf.Round(walkPhase / Mathf.PI) * Mathf.PI, dt * 8f);

        breathePhase += dt * 1.6f;
        float breathe = Mathf.Sin(breathePhase) * 0.012f;
        if (torso)
        {
            torso.localScale = new Vector3(1f + breathe * 0.35f, 1f + breathe, 1f + breathe * 0.35f);
        }

        float swing = moving ? Mathf.Sin(walkPhase) : 0f;
        float amp = planar > 5f ? 32f : 22f;
        if (!grounded) { swing = 0f; }

        if (leftArm) leftArm.localRotation = Quaternion.Euler(swing * amp, 0f, 10f + Mathf.Sin(breathePhase) * 2f);
        if (rightArm) rightArm.localRotation = Quaternion.Euler(-swing * amp, 0f, -10f - Mathf.Sin(breathePhase) * 2f);
        if (leftLeg) leftLeg.localRotation = Quaternion.Euler(-swing * amp * 1.1f, 0f, 0f);
        if (rightLeg) rightLeg.localRotation = Quaternion.Euler(swing * amp * 1.1f, 0f, 0f);

        if (!grounded && leftLeg && rightLeg)
        {
            leftLeg.localRotation = Quaternion.Euler(-12f, 0f, -4f);
            rightLeg.localRotation = Quaternion.Euler(-8f, 0f, 4f);
            if (leftArm) leftArm.localRotation = Quaternion.Euler(18f, 0f, 16f);
            if (rightArm) rightArm.localRotation = Quaternion.Euler(18f, 0f, -16f);
        }

        // Soft skirt and body bob while walking.
        float bob = moving ? Mathf.Abs(Mathf.Sin(walkPhase)) * 0.02f : 0f;
        if (hip) hip.localPosition = new Vector3(0f, 0.38f + bob, 0f);
        skirtSway = Mathf.Lerp(skirtSway, moving ? swing : Mathf.Sin(Time.time * 1.4f) * 0.15f, dt * 6f);
        if (skirt) skirt.localRotation = Quaternion.Euler(Mathf.Abs(skirtSway) * 3f, 0f, -skirtSway * 6f);

        if (head)
        {
            float headBob = moving ? Mathf.Sin(walkPhase * 2f) * 2.2f : Mathf.Sin(breathePhase) * 1.2f;
            head.localRotation = Quaternion.Euler(headBob, swing * 4f, 0f);
        }
    }

    static Transform Node(string name, Transform parent, Vector3 local)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = local;
        go.transform.localRotation = Quaternion.identity;
        go.transform.localScale = Vector3.one;
        return go.transform;
    }

    static GameObject ChildMesh(string name, Transform parent, Vector3 local, Quaternion rot, Mesh mesh, Material mat)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = local;
        go.transform.localRotation = rot;
        go.transform.localScale = Vector3.one;
        var mf = go.AddComponent<MeshFilter>();
        mf.sharedMesh = mesh;
        var mr = go.AddComponent<MeshRenderer>();
        mr.sharedMaterial = mat;
        mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
        mr.receiveShadows = true;
        return go;
    }

    static Material ToonMat(Color color, Color shadow, float spec, float outline)
    {
        var shader = Shader.Find("Ruanye/Toon") ?? Shader.Find("Legacy Shaders/Diffuse") ?? Shader.Find("Standard");
        var mat = new Material(shader) { color = color };
        if (mat.HasProperty("_Color")) mat.SetColor("_Color", color);
        if (mat.HasProperty("_ShadowColor")) mat.SetColor("_ShadowColor", shadow);
        if (mat.HasProperty("_Specular")) mat.SetFloat("_Specular", spec);
        if (mat.HasProperty("_OutlineWidth")) mat.SetFloat("_OutlineWidth", outline);
        if (mat.HasProperty("_OutlineColor")) mat.SetColor("_OutlineColor", Color.Lerp(shadow, new Color(0.15f, 0.12f, 0.18f), 0.5f));
        return mat;
    }

    static Material UnlitMat(Color color, bool transparent)
    {
        Shader shader;
        if (transparent)
            shader = Shader.Find("Ruanye/UnlitTransparent") ?? Shader.Find("Sprites/Default") ?? Shader.Find("Unlit/Transparent");
        else
            shader = Shader.Find("Ruanye/Unlit") ?? Shader.Find("Unlit/Color") ?? Shader.Find("Sprites/Default");
        var mat = new Material(shader) { color = color };
        if (mat.HasProperty("_Color")) mat.SetColor("_Color", color);
        if (transparent)
        {
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.renderQueue = 3000;
        }
        return mat;
    }
}
