using UnityEngine;

/// <summary>
/// Soft meadow HUD: start/pause card when the cursor is free, quiet playing chrome when locked.
/// IMGUI only — no extra UI packages.
/// </summary>
public class GameUI : MonoBehaviour
{
    const string Version = "v0.2.0";
    const string Title = "软风原野";
    const string Tagline = "在微风草地里自由奔跑";

    PlayerController player;
    Font font;

    GUIStyle titleStyle;
    GUIStyle taglineStyle;
    GUIStyle bodyStyle;
    GUIStyle keyStyle;
    GUIStyle mutedStyle;
    GUIStyle ctaLabelStyle;
    GUIStyle chipStyle;
    GUIStyle playingBrandStyle;
    GUIStyle playingHintStyle;

    Texture2D cardTex;
    Texture2D scrimTex;
    Texture2D ctaTex;
    Texture2D ctaHoverTex;
    Texture2D ctaActiveTex;
    Texture2D keyTex;
    Texture2D playingPanelTex;

    bool stylesReady;
    float pulseT;

    public static GameUI Create(PlayerController player)
    {
        var go = new GameObject("GameUI");
        var ui = go.AddComponent<GameUI>();
        ui.player = player;
        return ui;
    }

    void Update()
    {
        pulseT += Time.unscaledDeltaTime;

        bool unlocked = player == null || !player.CursorLocked;
        if (!unlocked) return;

        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetKeyDown(KeyCode.Space))
        {
            if (player != null) player.LockCursor();
        }
    }

    void EnsureStyles()
    {
        if (stylesReady && font != null) return;

        font = Font.CreateDynamicFontFromOSFont(new[]
        {
            "Microsoft YaHei UI",
            "Microsoft YaHei",
            "微软雅黑",
            "Noto Sans SC",
            "Source Han Sans SC",
            "SimHei",
            "PingFang SC",
            "Segoe UI",
            "Arial Unicode MS"
        }, 28);

        // Soft meadow palette — misty teal over grass, WCAG-friendly ink on dark panels.
        var ink = new Color(0.95f, 0.98f, 0.96f, 1f);
        var muted = new Color(0.78f, 0.88f, 0.84f, 1f);
        var accentInk = new Color(0.12f, 0.28f, 0.20f, 1f);

        cardTex = RoundRectTex(64, 64, 10, new Color(0.05f, 0.11f, 0.10f, 0.92f), new Color(0.48f, 0.80f, 0.64f, 0.65f));
        scrimTex = ColorTex(new Color(0.03f, 0.07f, 0.06f, 0.48f));
        ctaTex = RoundRectTex(64, 32, 8, new Color(0.30f, 0.66f, 0.48f, 1f), new Color(0.55f, 0.88f, 0.70f, 0.35f));
        ctaHoverTex = RoundRectTex(64, 32, 8, new Color(0.38f, 0.76f, 0.56f, 1f), new Color(0.70f, 0.95f, 0.80f, 0.45f));
        ctaActiveTex = RoundRectTex(64, 32, 8, new Color(0.24f, 0.54f, 0.40f, 1f), new Color(0.40f, 0.70f, 0.55f, 0.30f));
        keyTex = RoundRectTex(48, 24, 6, new Color(0.18f, 0.42f, 0.32f, 1f), new Color(0.55f, 0.85f, 0.70f, 0.40f));
        playingPanelTex = RoundRectTex(64, 40, 8, new Color(0.05f, 0.10f, 0.09f, 0.72f), new Color(0.45f, 0.75f, 0.60f, 0.35f));

        titleStyle = new GUIStyle
        {
            font = font,
            fontSize = 40,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleCenter,
            normal = { textColor = ink }
        };

        taglineStyle = new GUIStyle
        {
            font = font,
            fontSize = 19,
            alignment = TextAnchor.MiddleCenter,
            wordWrap = true,
            normal = { textColor = muted }
        };

        bodyStyle = new GUIStyle
        {
            font = font,
            fontSize = 17,
            alignment = TextAnchor.MiddleLeft,
            wordWrap = true,
            normal = { textColor = ink }
        };

        keyStyle = new GUIStyle
        {
            font = font,
            fontSize = 15,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleCenter,
            normal = { textColor = ink },
            padding = new RectOffset(8, 8, 4, 4)
        };

        mutedStyle = new GUIStyle
        {
            font = font,
            fontSize = 15,
            alignment = TextAnchor.MiddleCenter,
            normal = { textColor = muted }
        };

        ctaLabelStyle = new GUIStyle
        {
            font = font,
            fontSize = 22,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleCenter,
            normal = { textColor = Color.white },
            hover = { textColor = Color.white },
            active = { textColor = Color.white }
        };

        chipStyle = new GUIStyle
        {
            font = font,
            fontSize = 16,
            alignment = TextAnchor.MiddleLeft,
            normal = { textColor = ink },
            padding = new RectOffset(0, 0, 2, 2)
        };

        playingBrandStyle = new GUIStyle
        {
            font = font,
            fontSize = 17,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.UpperLeft,
            normal = { textColor = ink },
            padding = new RectOffset(14, 14, 10, 2)
        };

        playingHintStyle = new GUIStyle
        {
            font = font,
            fontSize = 14,
            alignment = TextAnchor.UpperLeft,
            normal = { textColor = muted },
            padding = new RectOffset(14, 14, 0, 10)
        };

        stylesReady = true;
    }

    static Texture2D ColorTex(Color c)
    {
        var t = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        t.SetPixels(new[] { c, c, c, c });
        t.Apply();
        t.wrapMode = TextureWrapMode.Clamp;
        t.filterMode = FilterMode.Bilinear;
        return t;
    }

    /// <summary>9-slice friendly rounded rect with a subtle border ring.</summary>
    static Texture2D RoundRectTex(int w, int h, int radius, Color fill, Color border)
    {
        var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
        var clear = new Color(0f, 0f, 0f, 0f);
        float r = radius;
        float cx0 = r - 0.5f, cy0 = r - 0.5f;
        float cx1 = w - r - 0.5f, cy1 = h - r - 0.5f;

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                float px = x;
                float py = y;
                float dx = 0f, dy = 0f;
                if (px < cx0) dx = cx0 - px;
                else if (px > cx1) dx = px - cx1;
                if (py < cy0) dy = cy0 - py;
                else if (py > cy1) dy = py - cy1;
                float dist = Mathf.Sqrt(dx * dx + dy * dy);
                float edge = dist - r;
                if (edge > 1.2f)
                {
                    t.SetPixel(x, y, clear);
                }
                else if (edge > -1.1f)
                {
                    float a = 1f - Mathf.Clamp01((edge + 1.1f) / 2.2f);
                    var c = Color.Lerp(fill, border, Mathf.Clamp01(edge + 1.1f));
                    c.a *= a;
                    t.SetPixel(x, y, c);
                }
                else
                {
                    t.SetPixel(x, y, fill);
                }
            }
        }

        t.Apply();
        t.wrapMode = TextureWrapMode.Clamp;
        t.filterMode = FilterMode.Bilinear;
        return t;
    }

    void OnGUI()
    {
        EnsureStyles();

        // Scale UI against height, but keep coordinates in screen pixels via inverse scale
        // so layout stays centered under Windows DPI quirks.
        float s = Mathf.Clamp(Screen.height / 900f, 0.75f, 1.35f);
        var old = GUI.matrix;
        GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(s, s, 1f));
        float sw = Screen.width / s;
        float sh = Screen.height / s;

        bool unlocked = player == null || !player.CursorLocked;
        if (unlocked)
            DrawStartPauseCard(sw, sh);
        else
            DrawPlayingChrome();

        GUI.matrix = old;
    }

    void DrawPlayingChrome()
    {
        float panelW = 236f;
        float panelH = 68f;
        var panel = new Rect(20f, 18f, panelW, panelH);
        GUI.DrawTexture(panel, playingPanelTex);
        GUI.Label(new Rect(panel.x, panel.y, panel.width, 34f), Title + "  " + Version, playingBrandStyle);
        GUI.Label(new Rect(panel.x, panel.y + 32f, panel.width, 28f), "Esc 暂停 · 滚轮缩放", playingHintStyle);
    }

    void DrawStartPauseCard(float sw, float sh)
    {
        GUI.DrawTexture(new Rect(0f, 0f, sw, sh), scrimTex);

        float cardW = 500f;
        float cardH = 448f;
        float cardX = (sw - cardW) * 0.5f;
        float cardY = Mathf.Max(24f, (sh - cardH) * 0.45f);
        var card = new Rect(cardX, cardY, cardW, cardH);

        GUI.DrawTexture(card, cardTex);

        float y = card.y + 30f;
        GUI.Label(new Rect(card.x + 24f, y, card.width - 48f, 46f), Title, titleStyle);
        y += 48f;
        GUI.Label(new Rect(card.x + 36f, y, card.width - 72f, 26f), Tagline, taglineStyle);
        y += 30f;
        GUI.Label(new Rect(card.x + 24f, y, card.width - 48f, 22f), Version + "  ·  点击草地也可开始", mutedStyle);
        y += 34f;

        float btnW = 268f;
        float btnH = 52f;
        var btnRect = new Rect(card.x + (card.width - btnW) * 0.5f, y, btnW, btnH);
        DrawCta(btnRect, "开始游玩", () =>
        {
            if (player != null) player.LockCursor();
        });
        y += btnH + 30f;

        float rowX = card.x + 56f;
        float rowW = card.width - 112f;
        DrawControlRow(rowX, y, rowW, "移动", "WASD / 方向键");
        y += 36f;
        DrawControlRow(rowX, y, rowW, "奔跑", "Shift");
        y += 36f;
        DrawControlRow(rowX, y, rowW, "跳跃", "空格");
        y += 36f;
        DrawControlRow(rowX, y, rowW, "视角", "鼠标 · 滚轮缩放");
        y += 42f;

        float glow = 0.75f + 0.2f * Mathf.Sin(pulseT * 2.2f);
        var prev = mutedStyle.normal.textColor;
        mutedStyle.normal.textColor = new Color(prev.r, prev.g, prev.b, glow);
        GUI.Label(new Rect(card.x + 24f, card.yMax - 40f, card.width - 48f, 24f),
            "回车 / 空格 开始 · Esc 返回此页", mutedStyle);
        mutedStyle.normal.textColor = prev;
    }

    void DrawCta(Rect rect, string label, System.Action onClick)
    {
        var e = Event.current;
        bool hover = rect.Contains(e.mousePosition);
        bool press = hover && (e.type == EventType.MouseDown || e.type == EventType.MouseDrag) && e.button == 0;

        Texture2D bg = ctaTex;
        if (press) bg = ctaActiveTex;
        else if (hover) bg = ctaHoverTex;

        float scale = hover ? 1.025f : 1f + 0.01f * Mathf.Sin(pulseT * 2.4f);
        var center = rect.center;
        var scaled = new Rect(
            center.x - rect.width * scale * 0.5f,
            center.y - rect.height * scale * 0.5f,
            rect.width * scale,
            rect.height * scale);

        GUI.DrawTexture(scaled, bg);
        GUI.Label(scaled, label, ctaLabelStyle);

        if (GUI.Button(rect, new GUIContent(string.Empty, "开始游玩"), GUIStyle.none))
            onClick?.Invoke();
    }

    void DrawControlRow(float x, float y, float width, string action, string keys)
    {
        float keyW = 72f;
        float keyH = 28f;
        GUI.DrawTexture(new Rect(x, y, keyW, keyH), keyTex);
        GUI.Label(new Rect(x, y, keyW, keyH), action, keyStyle);
        GUI.Label(new Rect(x + keyW + 18f, y, width - keyW - 18f, keyH), keys, chipStyle);
    }

    void OnDestroy()
    {
        DestroyTex(cardTex);
        DestroyTex(scrimTex);
        DestroyTex(ctaTex);
        DestroyTex(ctaHoverTex);
        DestroyTex(ctaActiveTex);
        DestroyTex(keyTex);
        DestroyTex(playingPanelTex);
    }

    static void DestroyTex(Texture2D t)
    {
        if (t != null) Destroy(t);
    }
}
