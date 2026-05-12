using UnityEngine;

/// <summary>
/// 由角色基准 + 修饰器聚合得到的本局数值快照。
/// </summary>
public readonly struct PlayerStatSnapshot
{
    public readonly int DamageFlatSum;
    public readonly float DamagePercentSum;
    public readonly float DamageFinalMultiplier;
    public readonly float MoveSpeedMultiplier;
    public readonly float AttackCooldownMultiplier;
    public readonly int MaxHealthBonusSum;

    public readonly int ArmorFlatSum;
    public readonly float DodgePercentSum;
    public readonly float CritChanceSum;
    public readonly float CritDamageMultiplierProduct;
    public readonly float AttackRangeMultiplier;
    public readonly float PickupRadiusMultiplier;
    public readonly float LifeStealPercentSum;

    public PlayerStatSnapshot(
        int damageFlatSum,
        float damagePercentSum,
        float damageFinalMultiplier,
        float moveSpeedMultiplier,
        float attackCooldownMultiplier,
        int maxHealthBonusSum,
        int armorFlatSum,
        float dodgePercentSum,
        float critChanceSum,
        float critDamageMultiplierProduct,
        float attackRangeMultiplier,
        float pickupRadiusMultiplier,
        float lifeStealPercentSum)
    {
        DamageFlatSum = damageFlatSum;
        DamagePercentSum = damagePercentSum;
        DamageFinalMultiplier = damageFinalMultiplier;
        MoveSpeedMultiplier = moveSpeedMultiplier;
        AttackCooldownMultiplier = attackCooldownMultiplier;
        MaxHealthBonusSum = maxHealthBonusSum;
        ArmorFlatSum = armorFlatSum;
        DodgePercentSum = dodgePercentSum;
        CritChanceSum = critChanceSum;
        CritDamageMultiplierProduct = critDamageMultiplierProduct;
        AttackRangeMultiplier = attackRangeMultiplier;
        PickupRadiusMultiplier = pickupRadiusMultiplier;
        LifeStealPercentSum = lifeStealPercentSum;
    }

    /// <summary>武器基础伤害经管线后的整型伤害（未roll暴击）。</summary>
    public int EvaluateDamage(int weaponBaseDamage)
    {
        float v = (weaponBaseDamage + DamageFlatSum) * (1f + DamagePercentSum / 100f) * DamageFinalMultiplier;
        return Mathf.Max(0, Mathf.RoundToInt(v));
    }

    public float EvaluateAttackCooldown(float weaponBaseCooldown)
    {
        return Mathf.Max(0.01f, weaponBaseCooldown * AttackCooldownMultiplier);
    }

    public float EvaluateMoveSpeedMultiplier()
    {
        return Mathf.Max(0.05f, MoveSpeedMultiplier);
    }

    public float EvaluateAttackRangeMultiplier()
    {
        return Mathf.Max(0.15f, AttackRangeMultiplier);
    }

    public float EvaluatePickupRadiusMultiplier()
    {
        return Mathf.Max(0.1f, PickupRadiusMultiplier);
    }

    public float EvaluateCritDamageMultiplier()
    {
        return Mathf.Max(1f, CritDamageMultiplierProduct);
    }

    /// <summary>是否闪避本次受击；闪避率总和封顶 90。</summary>
    public bool RollDodge()
    {
        float p = Mathf.Clamp(DodgePercentSum, 0f, 90f);
        return Random.value * 100f < p;
    }

    /// <summary>是否触发暴击；暴击率总和封顶 100。</summary>
    public bool RollCrit()
    {
        float p = Mathf.Clamp(CritChanceSum, 0f, 100f);
        return Random.value * 100f < p;
    }

    /// <summary>护甲减伤后至少为 1。</summary>
    public int MitigateIncomingDamage(int rawDamage)
    {
        int a = Mathf.Max(0, ArmorFlatSum);
        return Mathf.Max(1, rawDamage - a);
    }
}
