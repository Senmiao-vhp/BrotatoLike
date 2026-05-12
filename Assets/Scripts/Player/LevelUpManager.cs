using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 升级流程管理：经验达标自动升级并弹出三选一卡，支持一次刷新。
/// </summary>
public class LevelUpManager : MonoBehaviour
{
    public static LevelUpManager Instance { get; private set; }

    [Header("升级卡池")]
    [SerializeField] private ShopPoolDataSO levelUpPool;
    [SerializeField] private int defaultChoiceCount = 3;

    private readonly List<ShopItemDataSO> currentChoices = new List<ShopItemDataSO>();
    private bool isOpen;
    private bool hasRefreshed;
    private string message = string.Empty;
    private PlayerRuntimeStats cachedStats;

    public IReadOnlyList<ShopItemDataSO> CurrentChoices => currentChoices;
    public bool IsOpen => isOpen;
    public bool CanRefresh => isOpen && !hasRefreshed;
    public string Message => message;

    public event System.Action OnChoicesChanged;
    public event System.Action<bool> OnOpenChanged;
    public event System.Action<string> OnMessageChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        EnsurePool();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void Update()
    {
        if (GameManager.Instance == null || isOpen || GameManager.Instance.IsWorldPaused())
        {
            return;
        }

        if (GameManager.Instance.CanLevelUp() && GameManager.Instance.TryLevelUpWithExperience())
        {
            OpenLevelUpSelection();
        }
    }

    /// <summary>Boss 升级奖励后调用：立即打开选卡。</summary>
    public void OpenLevelUpSelection()
    {
        if (GameManager.Instance == null || isOpen || GameManager.Instance.IsGameOver() || GameManager.Instance.IsVictory())
        {
            return;
        }

        isOpen = true;
        hasRefreshed = false;
        GameManager.Instance.SetLevelUpOpen(true);
        RollChoices();
        SetMessage("请选择一张升级卡（可刷新 1 次）");
        OnOpenChanged?.Invoke(true);
    }

    public void TryRefreshOnce()
    {
        if (!isOpen)
        {
            return;
        }

        if (hasRefreshed)
        {
            SetMessage("本次升级已使用刷新");
            return;
        }

        hasRefreshed = true;
        RollChoices();
        SetMessage("已刷新一次");
    }

    public void SelectChoice(int index)
    {
        if (!isOpen || index < 0 || index >= currentChoices.Count)
        {
            return;
        }

        ShopItemDataSO card = currentChoices[index];
        if (card == null)
        {
            return;
        }

        if (!TryApplyCard(card))
        {
            SetMessage("该卡片已达上限，无法选择");
            return;
        }

        SetMessage($"已获得：{card.displayName}");
        CloseSelection();
        TryOpenNextPendingLevelUp();
    }

    private void TryOpenNextPendingLevelUp()
    {
        if (GameManager.Instance == null)
        {
            return;
        }

        if (!GameManager.Instance.CanLevelUp())
        {
            return;
        }

        if (GameManager.Instance.TryLevelUpWithExperience())
        {
            OpenLevelUpSelection();
        }
    }

    private void CloseSelection()
    {
        isOpen = false;
        currentChoices.Clear();
        OnChoicesChanged?.Invoke();
        OnOpenChanged?.Invoke(false);

        if (GameManager.Instance != null)
        {
            GameManager.Instance.SetLevelUpOpen(false);
        }
    }

    private bool TryApplyCard(ShopItemDataSO card)
    {
        if (card == null)
        {
            return false;
        }

        if (cachedStats == null)
        {
            cachedStats = FindObjectOfType<PlayerRuntimeStats>();
        }

        if (cachedStats == null)
        {
            return false;
        }

        if (card.maxStack > 0 && cachedStats.GetStackCount(card.itemId) >= card.maxStack)
        {
            return false;
        }

        return cachedStats.TryApplyCard(card);
    }

    private void RollChoices()
    {
        EnsurePool();
        currentChoices.Clear();

        int slotCount = levelUpPool != null && levelUpPool.slotCount > 0 ? levelUpPool.slotCount : defaultChoiceCount;
        int totalWeight = 0;
        for (int i = 0; i < levelUpPool.entries.Length; i++)
        {
            var e = levelUpPool.entries[i];
            if (e.item != null && e.weight > 0)
            {
                totalWeight += e.weight;
            }
        }

        for (int i = 0; i < slotCount; i++)
        {
            if (totalWeight <= 0)
            {
                currentChoices.Add(null);
                continue;
            }

            int roll = Random.Range(0, totalWeight);
            ShopItemDataSO picked = null;
            for (int j = 0; j < levelUpPool.entries.Length; j++)
            {
                var e = levelUpPool.entries[j];
                if (e.item == null || e.weight <= 0)
                {
                    continue;
                }

                roll -= e.weight;
                if (roll < 0)
                {
                    picked = e.item;
                    break;
                }
            }

            currentChoices.Add(picked);
        }

        OnChoicesChanged?.Invoke();
    }

    private void EnsurePool()
    {
        if (levelUpPool != null && levelUpPool.entries != null && levelUpPool.entries.Length > 0)
        {
            return;
        }

        levelUpPool = ScriptableObject.CreateInstance<ShopPoolDataSO>();
        levelUpPool.slotCount = Mathf.Max(3, defaultChoiceCount);
        levelUpPool.entries = new ShopPoolDataSO.WeightedItem[]
        {
            CreateRuntimeCard("hp_30", "生命上限 +30", "最大生命与当前生命 +30", ShopItemDataSO.StatEffectType.MaxHealthFlat, 30f, 9),
            CreateRuntimeCard("dmg_4", "伤害 +4", "每次攻击额外伤害 +4", ShopItemDataSO.StatEffectType.DamageFlat, 4f, 10),
            CreateRuntimeCard("spd_10", "移速 +10%", "移动速度提高 10%", ShopItemDataSO.StatEffectType.MoveSpeedPercent, 10f, 8),
            CreateRuntimeCard("aspd_12", "攻速 +12%", "攻击间隔进一步缩短", ShopItemDataSO.StatEffectType.AttackSpeedPercent, 12f, 7),
            CreateRuntimeCard("armor_3", "护甲 +3", "受到的伤害每击先减去 3", ShopItemDataSO.StatEffectType.ArmorFlat, 3f, 6),
            CreateRuntimeCard("crit_4", "暴击率 +4%", "近战暴击概率提高", ShopItemDataSO.StatEffectType.CritChancePercent, 4f, 6),
            CreateRuntimeCard("pickup_10", "拾取范围 +10%", "经验与血包吸附半径提高", ShopItemDataSO.StatEffectType.PickupRadiusPercent, 10f, 5)
        };
    }

    private static ShopPoolDataSO.WeightedItem CreateRuntimeCard(
        string id,
        string title,
        string desc,
        ShopItemDataSO.StatEffectType effectType,
        float value,
        int weight)
    {
        ShopItemDataSO card = ScriptableObject.CreateInstance<ShopItemDataSO>();
        card.itemId = id;
        card.displayName = title;
        card.description = desc;
        card.effectType = effectType;
        card.effectValue = value;
        card.maxStack = 5;
        card.rarityTier = 1;
        return new ShopPoolDataSO.WeightedItem { item = card, weight = weight };
    }

    private void SetMessage(string msg)
    {
        message = msg;
        OnMessageChanged?.Invoke(message);
    }
}
