using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 玩家本局属性：角色模板提供基准，升级卡写入修饰器；战斗与受击经快照读取。
/// </summary>
public class PlayerRuntimeStats : MonoBehaviour
{
    [Header("角色模板（可选；Start 时应用基准生命与移速）")]
    [SerializeField] private PlayerCharacterDataSO characterData;

    private readonly List<StatModifierRecord> modifierRecords = new List<StatModifierRecord>(48);
    private readonly Dictionary<string, int> stackCountByItemId = new Dictionary<string, int>();
    private PlayerHealth playerHealth;
    private PlayerCharacterDataSO activeCharacter;

    private PlayerStatSnapshot cachedSnapshot;
    private bool snapshotDirty = true;

    /// <summary>当前局生效的角色数据（可为 null）。</summary>
    public PlayerCharacterDataSO ActiveCharacter => activeCharacter;

    /// <summary>伤害 Flat 层合计（卡片）。</summary>
    public int BonusDamage => GetSnapshot().DamageFlatSum;

    public int BonusMaxHealth => GetSnapshot().MaxHealthBonusSum;

    public float MoveSpeedMultiplier => GetSnapshot().MoveSpeedMultiplier;

    public float AttackCooldownMultiplier => GetSnapshot().AttackCooldownMultiplier;

    public event System.Action OnStatsChanged;

    [Header("本局管线快照（Play 刷新）")]
    [SerializeField] private int inspectorBonusDamage;
    [SerializeField] private int inspectorBonusMaxHealth;
    [SerializeField] private float inspectorMoveSpeedMult = 1f;
    [SerializeField] private float inspectorAttackCooldownMult = 1f;
    [SerializeField] private float inspectorDamagePercentSum;
    [SerializeField] private int inspectorArmorFlat;
    [SerializeField] private float inspectorDodgePercent;
    [SerializeField] private float inspectorCritChance;
    [SerializeField] private float inspectorLifeStealPercent;

    private void Awake()
    {
        playerHealth = GetComponent<PlayerHealth>();
        modifierRecords.Clear();
        stackCountByItemId.Clear();
        snapshotDirty = true;
    }

    private void Start()
    {
        if (playerHealth == null)
        {
            playerHealth = GetComponent<PlayerHealth>();
        }

        if (characterData != null)
        {
            ApplyCharacter(characterData);
        }
    }

    /// <summary>应用角色模板（生命上限、移速基准、快照基准字段）。</summary>
    public void ApplyCharacter(PlayerCharacterDataSO data)
    {
        activeCharacter = data;
        if (playerHealth == null)
        {
            playerHealth = GetComponent<PlayerHealth>();
        }

        if (playerHealth != null && data != null)
        {
            playerHealth.ConfigureInitialStats(data.baseMaxHealth);
        }

        PlayerController pc = GetComponent<PlayerController>();
        if (pc != null && data != null)
        {
            pc.ApplyBaseMoveSpeed(data.baseMoveSpeed);
        }

        snapshotDirty = true;
        OnStatsChanged?.Invoke();
        SyncInspectorFields();
    }

    public PlayerStatSnapshot GetSnapshot()
    {
        if (snapshotDirty)
        {
            cachedSnapshot = PlayerStatAggregator.Build(modifierRecords, activeCharacter);
            snapshotDirty = false;
        }

        return cachedSnapshot;
    }

    /// <summary>武器基础伤害经管线；暴击时乘暴击伤害乘子。</summary>
    public int EvaluateOutgoingMeleeDamage(int weaponBaseDamage, out bool wasCrit)
    {
        PlayerStatSnapshot s = GetSnapshot();
        int baseHit = s.EvaluateDamage(weaponBaseDamage);
        wasCrit = s.RollCrit();
        if (!wasCrit)
        {
            return baseHit;
        }

        return Mathf.Max(0, Mathf.RoundToInt(baseHit * s.EvaluateCritDamageMultiplier()));
    }

    /// <summary>近战命中后按快照生命偷取百分比回复。</summary>
    public void ApplyLifeStealFromDamage(int damageDealt, PlayerHealth hp)
    {
        if (damageDealt <= 0 || hp == null)
        {
            return;
        }

        float pct = Mathf.Clamp(GetSnapshot().LifeStealPercentSum, 0f, 100f);
        if (pct <= 0f)
        {
            return;
        }

        int heal = Mathf.Max(0, Mathf.RoundToInt(damageDealt * (pct / 100f)));
        if (heal > 0)
        {
            hp.Heal(heal);
        }
    }

    public int EvaluateDamage(int weaponBaseDamage)
    {
        return GetSnapshot().EvaluateDamage(weaponBaseDamage);
    }

    public float EvaluateAttackCooldown(float weaponBaseCooldown)
    {
        return GetSnapshot().EvaluateAttackCooldown(weaponBaseCooldown);
    }

    public float EvaluateMoveSpeedMultiplier()
    {
        return GetSnapshot().EvaluateMoveSpeedMultiplier();
    }

    public float EvaluateAttackRangeMultiplier()
    {
        return GetSnapshot().EvaluateAttackRangeMultiplier();
    }

    /// <summary>最终吸附触发半径 = 角色基准 × 拾取乘子链。</summary>
    public float EvaluatePickupTriggerRadius()
    {
        float b = activeCharacter != null ? activeCharacter.basePickupRadius : 1.2f;
        return Mathf.Max(0.15f, b * GetSnapshot().EvaluatePickupRadiusMultiplier());
    }

    /// <summary>尝试应用升级卡；写入修饰器并刷新快照。</summary>
    public bool TryApplyCard(ShopItemDataSO item)
    {
        if (item == null || string.IsNullOrEmpty(item.itemId))
        {
            return false;
        }

        int stacks = stackCountByItemId.TryGetValue(item.itemId, out int c) ? c : 0;
        if (item.maxStack > 0 && stacks >= item.maxStack)
        {
            return false;
        }

        string src = item.itemId;
        switch (item.effectType)
        {
            case ShopItemDataSO.StatEffectType.MaxHealthFlat:
                int hp = Mathf.RoundToInt(item.effectValue);
                modifierRecords.Add(new StatModifierRecord(PlayerStatKind.MaxHealthBonus, StatModifierLayer.Flat, hp, src));
                if (playerHealth != null)
                {
                    playerHealth.AddMaxHealth(hp);
                }

                break;
            case ShopItemDataSO.StatEffectType.DamageFlat:
                modifierRecords.Add(new StatModifierRecord(PlayerStatKind.Damage, StatModifierLayer.Flat, item.effectValue, src));
                break;
            case ShopItemDataSO.StatEffectType.DamagePercent:
                modifierRecords.Add(new StatModifierRecord(PlayerStatKind.Damage, StatModifierLayer.Percent, item.effectValue, src));
                break;
            case ShopItemDataSO.StatEffectType.MoveSpeedPercent:
                modifierRecords.Add(new StatModifierRecord(
                    PlayerStatKind.MoveSpeed,
                    StatModifierLayer.Multiplier,
                    1f + item.effectValue / 100f,
                    src));
                break;
            case ShopItemDataSO.StatEffectType.AttackSpeedPercent:
                modifierRecords.Add(new StatModifierRecord(
                    PlayerStatKind.AttackCooldown,
                    StatModifierLayer.Multiplier,
                    1f / (1f + item.effectValue / 100f),
                    src));
                break;
            case ShopItemDataSO.StatEffectType.ArmorFlat:
                modifierRecords.Add(new StatModifierRecord(PlayerStatKind.Armor, StatModifierLayer.Flat, item.effectValue, src));
                break;
            case ShopItemDataSO.StatEffectType.DodgePercent:
                modifierRecords.Add(new StatModifierRecord(PlayerStatKind.Dodge, StatModifierLayer.Percent, item.effectValue, src));
                break;
            case ShopItemDataSO.StatEffectType.CritChancePercent:
                modifierRecords.Add(new StatModifierRecord(PlayerStatKind.CritChance, StatModifierLayer.Percent, item.effectValue, src));
                break;
            case ShopItemDataSO.StatEffectType.CritDamagePercent:
                modifierRecords.Add(new StatModifierRecord(
                    PlayerStatKind.CritDamageMultiplier,
                    StatModifierLayer.Multiplier,
                    1f + item.effectValue / 100f,
                    src));
                break;
            case ShopItemDataSO.StatEffectType.AttackRangePercent:
                modifierRecords.Add(new StatModifierRecord(
                    PlayerStatKind.AttackRange,
                    StatModifierLayer.Multiplier,
                    1f + item.effectValue / 100f,
                    src));
                break;
            case ShopItemDataSO.StatEffectType.PickupRadiusPercent:
                modifierRecords.Add(new StatModifierRecord(
                    PlayerStatKind.PickupRadius,
                    StatModifierLayer.Multiplier,
                    1f + item.effectValue / 100f,
                    src));
                break;
            case ShopItemDataSO.StatEffectType.LifeStealPercent:
                modifierRecords.Add(new StatModifierRecord(PlayerStatKind.LifeSteal, StatModifierLayer.Percent, item.effectValue, src));
                break;
        }

        stackCountByItemId[item.itemId] = stacks + 1;
        snapshotDirty = true;
        OnStatsChanged?.Invoke();
        SyncInspectorFields();
        return true;
    }

    public int GetStackCount(string itemId)
    {
        return stackCountByItemId.TryGetValue(itemId, out int c) ? c : 0;
    }

    private void LateUpdate()
    {
        if (!Application.isPlaying)
        {
            return;
        }

        SyncInspectorFields();
    }

    private void SyncInspectorFields()
    {
        PlayerStatSnapshot s = GetSnapshot();
        inspectorBonusDamage = s.DamageFlatSum;
        inspectorBonusMaxHealth = s.MaxHealthBonusSum;
        inspectorMoveSpeedMult = s.MoveSpeedMultiplier;
        inspectorAttackCooldownMult = s.AttackCooldownMultiplier;
        inspectorDamagePercentSum = s.DamagePercentSum;
        inspectorArmorFlat = s.ArmorFlatSum;
        inspectorDodgePercent = s.DodgePercentSum;
        inspectorCritChance = s.CritChanceSum;
        inspectorLifeStealPercent = s.LifeStealPercentSum;
    }
}
