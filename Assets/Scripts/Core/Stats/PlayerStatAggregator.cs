using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 将角色基准与 StatModifierRecord 聚合为 PlayerStatSnapshot。
/// </summary>
public static class PlayerStatAggregator
{
    public static PlayerStatSnapshot Build(IReadOnlyList<StatModifierRecord> records, PlayerCharacterDataSO character)
    {
        int dFlat = 0;
        float dPct = character != null ? character.globalDamagePercent : 0f;
        float dFinal = 1f;
        float move = 1f;
        float atkCd = 1f;
        int hpBonus = 0;

        int armor = character != null ? character.baseArmorFlat : 0;
        float dodge = character != null ? character.baseDodgePercent : 0f;
        float critChance = character != null ? character.baseCritChancePercent : 0f;
        float critMult = character != null ? Mathf.Max(1f, character.baseCritDamageMultiplier) : 2f;
        float atkRange = character != null ? Mathf.Max(0.05f, character.baseAttackRangeMultiplier) : 1f;
        float pickup = 1f;
        float lifeSteal = character != null ? character.baseLifeStealPercent : 0f;

        if (records == null)
        {
            return FinalSnapshot(
                dFlat,
                dPct,
                dFinal,
                move,
                atkCd,
                hpBonus,
                armor,
                dodge,
                critChance,
                critMult,
                atkRange,
                pickup,
                lifeSteal);
        }

        for (int i = 0; i < records.Count; i++)
        {
            StatModifierRecord r = records[i];
            switch (r.Kind)
            {
                case PlayerStatKind.Damage:
                    switch (r.Layer)
                    {
                        case StatModifierLayer.Flat:
                            dFlat += Mathf.RoundToInt(r.Value);
                            break;
                        case StatModifierLayer.Percent:
                            dPct += r.Value;
                            break;
                        case StatModifierLayer.FinalMultiply:
                        case StatModifierLayer.Multiplier:
                            dFinal *= r.Value;
                            break;
                    }

                    break;
                case PlayerStatKind.MoveSpeed:
                    if (r.Layer == StatModifierLayer.Multiplier)
                    {
                        move *= r.Value;
                    }

                    break;
                case PlayerStatKind.AttackCooldown:
                    if (r.Layer == StatModifierLayer.Multiplier)
                    {
                        atkCd *= r.Value;
                    }

                    break;
                case PlayerStatKind.MaxHealthBonus:
                    if (r.Layer == StatModifierLayer.Flat)
                    {
                        hpBonus += Mathf.RoundToInt(r.Value);
                    }

                    break;
                case PlayerStatKind.Armor:
                    if (r.Layer == StatModifierLayer.Flat)
                    {
                        armor += Mathf.RoundToInt(r.Value);
                    }

                    break;
                case PlayerStatKind.Dodge:
                    if (r.Layer == StatModifierLayer.Percent)
                    {
                        dodge += r.Value;
                    }

                    break;
                case PlayerStatKind.CritChance:
                    if (r.Layer == StatModifierLayer.Percent)
                    {
                        critChance += r.Value;
                    }

                    break;
                case PlayerStatKind.CritDamageMultiplier:
                    if (r.Layer == StatModifierLayer.Multiplier)
                    {
                        critMult *= r.Value;
                    }

                    break;
                case PlayerStatKind.AttackRange:
                    if (r.Layer == StatModifierLayer.Multiplier)
                    {
                        atkRange *= r.Value;
                    }

                    break;
                case PlayerStatKind.PickupRadius:
                    if (r.Layer == StatModifierLayer.Multiplier)
                    {
                        pickup *= r.Value;
                    }

                    break;
                case PlayerStatKind.LifeSteal:
                    if (r.Layer == StatModifierLayer.Percent)
                    {
                        lifeSteal += r.Value;
                    }

                    break;
            }
        }

        return FinalSnapshot(
            dFlat,
            dPct,
            dFinal,
            move,
            atkCd,
            hpBonus,
            armor,
            dodge,
            critChance,
            critMult,
            atkRange,
            pickup,
            lifeSteal);
    }

    private static PlayerStatSnapshot FinalSnapshot(
        int dFlat,
        float dPct,
        float dFinal,
        float move,
        float atkCd,
        int hpBonus,
        int armor,
        float dodge,
        float critChance,
        float critMult,
        float atkRange,
        float pickup,
        float lifeSteal)
    {
        return new PlayerStatSnapshot(
            dFlat,
            dPct,
            dFinal,
            move,
            atkCd,
            hpBonus,
            armor,
            dodge,
            critChance,
            critMult,
            atkRange,
            pickup,
            lifeSteal);
    }
}
