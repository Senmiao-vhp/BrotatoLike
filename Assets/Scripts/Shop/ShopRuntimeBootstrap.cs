using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// 场景加载后确保升级与玩家成长组件存在（无需手工挂引用即可跑通验收）。
/// </summary>
public static class ShopRuntimeBootstrap
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void EnsureRuntimeSystems()
    {
        EnsureUiInputInfrastructure();

        if (Object.FindObjectOfType<LevelUpManager>() == null)
        {
            new GameObject("LevelUpManager").AddComponent<LevelUpManager>();
        }

        Canvas canvas = Object.FindObjectOfType<Canvas>();
        if (canvas != null && canvas.GetComponent<LevelUpUI>() == null)
        {
            canvas.gameObject.AddComponent<LevelUpUI>();
        }

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null && player.GetComponent<PlayerRuntimeStats>() == null)
        {
            player.AddComponent<PlayerRuntimeStats>();
        }

        if (player != null && player.GetComponentInChildren<PlayerMagnetZone>(true) == null)
        {
            GameObject zone = new GameObject("PickupMagnet");
            zone.transform.SetParent(player.transform, false);
            zone.transform.localPosition = Vector3.zero;
            zone.AddComponent<CircleCollider2D>();
            zone.AddComponent<PlayerMagnetZone>();
        }
    }

    /// <summary>
    /// uGUI 点击依赖 EventSystem + GraphicRaycaster；场景内仅有 Canvas 时常见缺失，导致按钮无响应。
    /// </summary>
    private static void EnsureUiInputInfrastructure()
    {
        if (Object.FindObjectOfType<EventSystem>() == null)
        {
            GameObject esGo = new GameObject("EventSystem");
            esGo.AddComponent<EventSystem>();
            esGo.AddComponent<StandaloneInputModule>();
        }

        Canvas[] canvases = Object.FindObjectsOfType<Canvas>();
        for (int i = 0; i < canvases.Length; i++)
        {
            Canvas c = canvases[i];
            if (c != null && c.GetComponent<GraphicRaycaster>() == null)
            {
                c.gameObject.AddComponent<GraphicRaycaster>();
            }
        }
    }
}
