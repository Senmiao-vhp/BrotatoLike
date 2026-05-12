using UnityEngine;

/// <summary>
/// 武器数据：范围、冷却、基础伤害与策略类型（数据驱动）。
/// </summary>
[CreateAssetMenu(fileName = "WeaponData", menuName = "Brotato/Weapon Data")]
public class WeaponDataSO : ScriptableObject
{
    [Min(0.1f)]
    public float attackRange = 2f;
    [Min(0.05f)]
    public float attackCooldown = 0.5f;
    [Min(0f)]
    public int baseDamage = 10;

    public PlayerAttackStrategyKind strategyKind = PlayerAttackStrategyKind.MeleeOverlap;
}
