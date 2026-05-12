#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// 近战小兵导入图：将接近纯黑的像素改为透明，便于 Sprite 叠加染色。</summary>
public static class MeleeGruntBlackToAlphaMenu
{
    private const string TextureGuid = "c299e53e07b10a6448dd80235f4a7df0";

    [MenuItem("Tools/Enemy Art/近战小兵图 黑底转透明")]
    private static void ConvertBlackBackgroundToAlpha()
    {
        string path = AssetDatabase.GUIDToAssetPath(TextureGuid);
        if (string.IsNullOrEmpty(path))
        {
            Debug.LogError("[MeleeGruntBlackToAlpha] 未找到 GUID 对应资源，请确认 PNG 仍在 Assets 内。");
            return;
        }

        byte[] raw = File.ReadAllBytes(path);
        Texture2D work = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        if (!work.LoadImage(raw))
        {
            Debug.LogError("[MeleeGruntBlackToAlpha] LoadImage 失败: " + path);
            Object.DestroyImmediate(work);
            return;
        }

        Color32[] px = work.GetPixels32();
        byte thr = 18;
        for (int i = 0; i < px.Length; i++)
        {
            Color32 c = px[i];
            if (c.r <= thr && c.g <= thr && c.b <= thr)
            {
                px[i] = new Color32(0, 0, 0, 0);
            }
        }

        work.SetPixels32(px);
        work.Apply(false, false);
        byte[] outPng = work.EncodeToPNG();
        Object.DestroyImmediate(work);

        File.WriteAllBytes(path, outPng);
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        Debug.Log("[MeleeGruntBlackToAlpha] 已处理: " + path);
    }
}
#endif
