using UnityEngine;

/// <summary>
/// 单条升级卡数据：叠加上限与对玩家属性的效果类型（数据驱动）。
/// </summary>
[CreateAssetMenu(fileName = "ShopItem", menuName = "Brotato/Shop Item")]
public class ShopItemDataSO : ScriptableObject
{
    public enum StatEffectType
    {
        MaxHealthFlat,
        DamageFlat,
        /// <summary>总伤害百分比加算（如 8 表示 +8%）。</summary>
        DamagePercent,
        MoveSpeedPercent,
        AttackSpeedPercent,
        /// <summary>固定护甲。</summary>
        ArmorFlat,
        /// <summary>闪避率 +X%（与角色基础加算，快照封顶 90）。</summary>
        DodgePercent,
        /// <summary>暴击率 +X%。</summary>
        CritChancePercent,
        /// <summary>暴击伤害：每层为乘子 (1 + X/100)。</summary>
        CritDamagePercent,
        /// <summary>攻击范围：每层乘子 (1 + X/100)。</summary>
        AttackRangePercent,
        /// <summary>拾取范围：每层乘子 (1 + X/100)。</summary>
        PickupRadiusPercent,
        /// <summary>近战吸血：造成伤害的 X% 回复生命。</summary>
        LifeStealPercent
    }

    [Header("标识")]
    [Tooltip("本局内唯一键，用于叠加上限统计；同一商品多次购买须共用同一 itemId；勿留空。")]
    public string itemId;

    [Header("展示")]
    [Tooltip("升级卡标题，玩家可见。")]
    public string displayName;
    [TextArea(2, 4)]
    [Tooltip("升级卡说明文案，玩家可见。")]
    public string description;

    [Header("稀有度（展示用）")]
    public int rarityTier = 1;

    /// <summary>0 表示不限制叠加上限。</summary>
    public int maxStack = 5;

    [Header("效果")]
    public StatEffectType effectType = StatEffectType.DamageFlat;
    /// <summary>按 effectType 解释：生命/伤害/护甲为整数增量；其余多为百分比（如 10 表示 +10%）。</summary>
    public float effectValue = 5f;
}
