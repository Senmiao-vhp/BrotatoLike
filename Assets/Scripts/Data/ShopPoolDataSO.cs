using UnityEngine;

/// <summary>
/// 升级选卡池：带权重的卡片条目与展示槽位。
/// </summary>
[CreateAssetMenu(fileName = "ShopPool", menuName = "Brotato/Shop Pool")]
public class ShopPoolDataSO : ScriptableObject
{
    [System.Serializable]
    public struct WeightedItem
    {
        public ShopItemDataSO item;
        [Min(1)] public int weight;
    }

    [Header("商品池")]
    public WeightedItem[] entries;

    [Header("展示槽位")]
    [Min(1)] public int slotCount = 3;
}
