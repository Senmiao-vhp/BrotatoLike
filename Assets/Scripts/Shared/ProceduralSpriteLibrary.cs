using UnityEngine;

/// <summary>
/// 运行时生成中性占位 Sprite（白形 + Renderer 染色），无外部贴图依赖。
/// </summary>
public static class ProceduralSpriteLibrary
{
    private const int DefaultSize = 64;
    private const float PixelsPerUnit = 48f;

    private static Sprite playerDiamond;
    private static Sprite enemyMeleeBlob;
    private static Sprite enemyRangedBlob;
    /// <summary>玩家：青蓝菱形描边，便于与敌人区分。</summary>
    public static Sprite GetPlayerBody()
    {
        if (playerDiamond == null)
        {
            playerDiamond = CreateDiamond(DefaultSize, new Color(0.15f, 0.75f, 0.92f, 1f), new Color(0.02f, 0.35f, 0.5f, 1f));
        }

        return playerDiamond;
    }

    /// <summary>敌人未配置 enemySprite 时使用；近战圆、远程略方，均为白底供染色。</summary>
    public static Sprite GetEnemyBody(bool ranged)
    {
        if (ranged)
        {
            if (enemyRangedBlob == null)
            {
                enemyRangedBlob = CreateSoftEllipse(DefaultSize, 0.42f, 0.34f);
            }

            return enemyRangedBlob;
        }

        if (enemyMeleeBlob == null)
        {
            enemyMeleeBlob = CreateSoftCircle(DefaultSize);
        }

        return enemyMeleeBlob;
    }

    private static Sprite CreateSoftCircle(int size)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;
        float cx = (size - 1) * 0.5f;
        float radius = size * 0.42f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float d = Mathf.Sqrt((x - cx) * (x - cx) + (y - cx) * (y - cx));
                float t = 1f - Mathf.Clamp01((d - (radius - 3f)) / 4f);
                t = Mathf.Clamp01(t);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, t));
            }
        }

        tex.Apply(false, true);
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), PixelsPerUnit, 0, SpriteMeshType.FullRect);
    }

    private static Sprite CreateSoftEllipse(int size, float rxNorm, float ryNorm)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;
        float cx = (size - 1) * 0.5f;
        float rx = size * rxNorm;
        float ry = size * ryNorm;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float nx = (x - cx) / Mathf.Max(0.001f, rx);
                float ny = (y - cx) / Mathf.Max(0.001f, ry);
                float d = Mathf.Sqrt(nx * nx + ny * ny);
                float t = 1f - Mathf.Clamp01((d - 0.88f) / 0.22f);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(t)));
            }
        }

        tex.Apply(false, true);
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), PixelsPerUnit, 0, SpriteMeshType.FullRect);
    }

    private static Sprite CreateDiamond(int size, Color fill, Color edge)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;
        float cx = (size - 1) * 0.5f;
        float r = size * 0.4f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = Mathf.Abs(x - cx);
                float dy = Mathf.Abs(y - cx);
                float m = dx + dy;
                float t = 1f - Mathf.Clamp01((m - (r - 2f)) / 3.5f);
                t = Mathf.Clamp01(t);
                if (t <= 0.001f)
                {
                    tex.SetPixel(x, y, Color.clear);
                    continue;
                }

                float edgeBlend = Mathf.Clamp01((m - (r - 6f)) / 5f);
                Color c = Color.Lerp(fill, edge, edgeBlend);
                c.a = t;
                tex.SetPixel(x, y, c);
            }
        }

        tex.Apply(false, true);
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), PixelsPerUnit, 0, SpriteMeshType.FullRect);
    }
}
