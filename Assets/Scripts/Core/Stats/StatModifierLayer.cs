/// <summary>
/// 修饰层：伤害类为 Flat → Percent 求和 → Final 连乘；移速/冷却为乘子链。
/// </summary>
public enum StatModifierLayer
{
    /// <summary>伤害：整数加算。</summary>
    Flat = 0,
    /// <summary>伤害：百分比加算（如 10 表示 +10% 总伤）。</summary>
    Percent = 1,
    /// <summary>伤害：最终乘子（连乘）。</summary>
    FinalMultiply = 2,
    /// <summary>移速/攻击间隔：每层为乘子（如 1.1 表示 ×1.1）。</summary>
    Multiplier = 3
}
