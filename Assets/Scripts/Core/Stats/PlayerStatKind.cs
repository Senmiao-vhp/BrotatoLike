/// <summary>
/// 玩家局内可修饰属性枚举；与修饰器管线一一对应。
/// </summary>
public enum PlayerStatKind
{
    Damage = 0,
    MoveSpeed = 1,
    AttackCooldown = 2,
    MaxHealthBonus = 3,
    /// <summary>受击：固定减伤（先扣护甲再保下限）。</summary>
    Armor = 4,
    /// <summary>受击：闪避率百分比加算。</summary>
    Dodge = 5,
    /// <summary>输出：暴击率百分比加算。</summary>
    CritChance = 6,
    /// <summary>输出：暴击伤害乘子链（连乘）。</summary>
    CritDamageMultiplier = 7,
    /// <summary>输出：攻击范围乘子链。</summary>
    AttackRange = 8,
    /// <summary>拾取：吸附范围乘子链。</summary>
    PickupRadius = 9,
    /// <summary>输出：生命偷取百分比加算。</summary>
    LifeSteal = 10
}
