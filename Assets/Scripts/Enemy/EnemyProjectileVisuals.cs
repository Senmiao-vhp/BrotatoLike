using UnityEngine;

/// <summary>
/// 运行时生成极简弹体贴图，避免依赖 Resources 预制体。
/// </summary>
public static class EnemyProjectileVisuals
{
    private static Sprite cachedDot;

    public static Sprite WhiteDotSprite
    {
        get
        {
            if (cachedDot != null)
            {
                return cachedDot;
            }

            Texture2D tex = Texture2D.whiteTexture;
            cachedDot = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 16f);
            return cachedDot;
        }
    }
}
