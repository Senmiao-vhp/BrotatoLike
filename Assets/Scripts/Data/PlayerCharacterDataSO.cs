using UnityEngine;

/// <summary>
/// 角色模板：局外/选人配置的本局基础属性；与升级卡修饰器在快照中合并。
/// </summary>
[CreateAssetMenu(fileName = "PlayerCharacter", menuName = "Brotato/Player Character")]
public class PlayerCharacterDataSO : ScriptableObject
{
    [Header("标识")]
    [Tooltip("存档与逻辑用唯一键。")]
    public string characterId = "default";
    [Tooltip("展示名。")]
    public string displayName = "默认土豆";

    [Header("生存")]
    [Min(1)]
    public int baseMaxHealth = 100;
    [Tooltip("固定护甲：受击伤害先减护甲再下限 1。")]
    public int baseArmorFlat;
    [Range(0f, 90f)]
    [Tooltip("闪避率 0–90；与卡片闪避百分比加算后封顶 90。")]
    public float baseDodgePercent;

    [Header("机动")]
    [Min(0.1f)]
    public float baseMoveSpeed = 3f;

    [Header("输出")]
    [Tooltip("全局总伤百分比加算（如 5 表示 +5%，与升级卡 DamagePercent 同层）。")]
    public float globalDamagePercent;
    [Range(0f, 100f)]
    public float baseCritChancePercent;
    [Min(1f)]
    [Tooltip("暴击时伤害乘子（如 2 表示 200% 非暴伤害）。")]
    public float baseCritDamageMultiplier = 2f;
    [Min(0.05f)]
    [Tooltip("攻击范围乘子；与卡片 AttackRangePercent 叠乘。")]
    public float baseAttackRangeMultiplier = 1f;

    [Header("资源与拾取")]
    [Min(0.1f)]
    [Tooltip("吸附触发球基准半径（世界单位）。")]
    public float basePickupRadius = 1.2f;
    [Range(0f, 100f)]
    [Tooltip("近战命中时按造成伤害百分比回复生命。")]
    public float baseLifeStealPercent;
}
