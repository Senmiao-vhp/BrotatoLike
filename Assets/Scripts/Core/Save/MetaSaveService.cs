using System;
using System.IO;
using UnityEngine;

/// <summary>
/// 局外 Meta 存档骨架：JSON 持久化至 persistentDataPath。
/// </summary>
public static class MetaSaveService
{
    private const int CurrentVersion = 1;
    private const string FileName = "brotatolike_meta.json";

    [Serializable]
    public class MetaSaveRoot
    {
        public int version = CurrentVersion;
    }

    private static string SavePath => Path.Combine(Application.persistentDataPath, FileName);

    /// <summary>启动时读取一次，校验反序列化；文件不存在则返回默认。</summary>
    public static MetaSaveRoot LoadOrDefault()
    {
        if (!File.Exists(SavePath))
        {
            return new MetaSaveRoot();
        }

        try
        {
            string json = File.ReadAllText(SavePath);
            MetaSaveRoot root = JsonUtility.FromJson<MetaSaveRoot>(json);
            return root ?? new MetaSaveRoot();
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[MetaSaveService] 读取失败，使用默认。 " + ex.Message);
            return new MetaSaveRoot();
        }
    }

    /// <summary>写入当前骨架（后续可扩展解锁、成就字段）。</summary>
    public static void Save(MetaSaveRoot root)
    {
        if (root == null)
        {
            root = new MetaSaveRoot();
        }

        root.version = Mathf.Max(1, root.version);
        string json = JsonUtility.ToJson(root, true);
        File.WriteAllText(SavePath, json);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void BootstrapLoad()
    {
        MetaSaveRoot _ = LoadOrDefault();
    }
}
