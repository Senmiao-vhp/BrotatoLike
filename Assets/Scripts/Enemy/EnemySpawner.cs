using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 波次生成：难度曲线、小 Boss（5 倍）、关底 Boss（血量为小 Boss 的 3 倍）、近战/远程混合。
/// </summary>
public class EnemySpawner : MonoBehaviour
{
    [Tooltip("通用敌人预制体（未单独设置近战/远程预制体时作为回退）。")]
    public GameObject enemyPrefab;
    [Tooltip("近战敌人预制体（可选，未设置时回退到 Enemy Prefab）。")]
    public GameObject meleeEnemyPrefab;
    [Tooltip("远程敌人预制体（可选，未设置时回退到 Enemy Prefab）。")]
    public GameObject rangedEnemyPrefab;
    public float spawnRadius = 8f;
    [Tooltip("第 1 波普通怪数量基数。")]
    public int enemiesPerWave = 5;
    [Tooltip("每升一波线性增加普通怪数量（与波次正相关）。")]
    public int enemiesPerWaveGrowth = 2;
    [Tooltip("每升一波额外增加 (波次-1)×本值 的普通怪，强化与波次正相关（0 关闭）。")]
    [Min(0)]
    public int enemiesPerWaveWaveIndexBonus = 0;
    [Tooltip("完成该波清场后若为最后一波则通关；否则等待后继续下一波。")]
    [Min(1)]
    public int totalWaves = 5;

    [Header("数据模板（空则运行时创建默认近战/远程）")]
    [SerializeField] private EnemyDataSO meleeData;
    [SerializeField] private EnemyDataSO rangedData;

    [Header("数值曲线")]
    [Range(0f, 0.5f)]
    [Tooltip("生命/伤害/赏金相对波动比例。")]
    public float statVariancePercent = 0.12f;
    [Tooltip("每过一关，生命/伤害线性缩放增量（如 0.1 表示第 2 波起 +10%）。")]
    public float waveStatScalePerWave = 0.1f;
    [Range(0f, 1f)]
    [Tooltip("普通怪中远程所占比例。")]
    public float rangedSpawnWeight = 0.35f;

    [System.Serializable]
    public struct LegacyEnemySpawnWeight
    {
        public EnemyDataSO template;
        [Min(0f)]
        public float weight;
    }

    [Header("Legacy 种类池（空则仅用 melee/ranged 单模板）")]
    [SerializeField] private LegacyEnemySpawnWeight[] legacyMeleeWeights;
    [SerializeField] private LegacyEnemySpawnWeight[] legacyRangedWeights;

    [Header("波次表（可选）")]
    [Tooltip("为 true 且当前波在 Wave Data Table 中有非空条目时，按该 WaveDataSO 生成；否则走下方 Legacy 参数。")]
    [SerializeField] private bool useWaveDataTable;
    [Tooltip("索引 0 = 第 1 波；条目可为空则该波回退 Legacy。")]
    [SerializeField] private WaveDataSO[] waveDataTable;

    [Header("Boss")]
    [Min(1)]
    public int bossWaveInterval = 5;
    [Tooltip("小 Boss 相对同波普通怪面板倍率。")]
    public float bossStatMultiplier = 5f;
    [Tooltip("关底 Boss 生命 = 同波小 Boss 生命 × 该系数（仅生命）。")]
    public float finalBossHpMultiplier = 3f;
    public Color miniBossTint = new Color(1f, 0.92f, 0.12f, 1f);
    public Color finalBossTint = new Color(1f, 0.88f, 0.05f, 1f);

    [Tooltip("小 Boss（非关底）时覆盖 EnemyDataSO 立绘；空则沿用数据表。")]
    [SerializeField] private Sprite miniBossPortraitSprite;

    [Tooltip("关底 Boss 时覆盖 EnemyDataSO 立绘；空则沿用数据表。")]
    [SerializeField] private Sprite finalBossPortraitSprite;

    [Header("对象池")]
    [Tooltip("为 true 时从池取还敌人实例，降低 GC 与 Instantiate 开销。")]
    [SerializeField] private bool useEnemyPooling = true;

    [Header("关卡定义（可选）")]
    [Tooltip("绑定后休整时长优先取资产；未绑定则用下方波间秒数。")]
    [SerializeField] private LevelDefinitionSO levelDefinition;
    [Min(0f)]
    [Tooltip("清场后至下一波生成的实时等待秒数（无 LevelDefinition 时生效）。")]
    [SerializeField] private float waveIntermissionSeconds = 3f;

    [Header("波次生成窗口")]
    [Min(0.01f)]
    [Tooltip("单波生成节奏的上限参考窗口（秒，缩放时间）；实际步间取 min(匀分间隔, Max Spawn Gap)。")]
    [SerializeField] private float waveSpawnDurationSeconds = 12f;
    [Min(0.02f)]
    [Tooltip("相邻两只生成之间的最大等待（秒）；避免少怪时匀分 30s 导致过慢。")]
    [SerializeField] private float maxSpawnGapSeconds = 0.32f;

    [Header("体型（世界缩放）")]
    [Tooltip("普通怪最终 scale ≈ 本值 × EnemyData.visualScale；与玩家同量级。")]
    [SerializeField] private float normalEnemyScale = 0.56f;
    [Tooltip("小 Boss 在普通怪基础上的额外倍率。")]
    [SerializeField] private float miniBossScale = 1.55f;
    [Tooltip("关底 Boss 在普通怪基础上的倍率（明显大于杂兵）。")]
    [SerializeField] private float finalBossScale = 2.35f;

    private int currentWave = 1;
    private int enemiesSpawnedInWave = 0;
    private int enemiesKilledInWave = 0;
    private bool isSpawning = false;
    /// <summary>本波生效的刷怪环半径（表驱动可覆盖）。</summary>
    private float activeSpawnRadius = 8f;

    private Transform enemyPoolParent;
    private readonly Dictionary<int, SimpleGameObjectPool> enemyPoolsByPrefabId = new Dictionary<int, SimpleGameObjectPool>(4);
    private LevelWaveSession waveSession;
    private float spawnPhaseStartTime;
    private float combatPhaseStartTime;

    public static EnemySpawner Instance { get; private set; }

    public int CurrentWave => currentWave;
    public int TotalWaves => GetEffectiveTotalWaves();
    public event System.Action<int, int> OnWaveProgressChanged;
    public event System.Action<int> OnWaveCleared;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        EnsureDefaultEnemyData();
        waveSession = GetComponent<LevelWaveSession>();
        if (waveSession == null)
        {
            waveSession = gameObject.AddComponent<LevelWaveSession>();
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    /// <summary>池化敌人死亡时取消波次计数订阅。</summary>
    public void UnregisterEnemyFromSpawner(EnemyHealth eh)
    {
        if (eh != null)
        {
            eh.OnDeath -= OnEnemyDeath;
        }
    }

    private SimpleGameObjectPool GetOrCreateEnemyPool(GameObject prefab)
    {
        int key = prefab.GetInstanceID();
        if (!enemyPoolsByPrefabId.TryGetValue(key, out SimpleGameObjectPool pool))
        {
            if (enemyPoolParent == null)
            {
                GameObject root = new GameObject("_EnemyPools");
                root.transform.SetParent(transform, false);
                enemyPoolParent = root.transform;
            }

            pool = new SimpleGameObjectPool(prefab, enemyPoolParent);
            enemyPoolsByPrefabId.Add(key, pool);
        }

        return pool;
    }

    private void Start()
    {
        if (!ValidateRuntimeConfig())
        {
            enabled = false;
            return;
        }

        NotifyWaveProgressChanged();
        StartCoroutine(SpawnWave());
    }

    private void EnsureDefaultEnemyData()
    {
        if (meleeData == null)
        {
            meleeData = ScriptableObject.CreateInstance<EnemyDataSO>();
            meleeData.enemyName = "MeleeGrunt";
            meleeData.enemyColor = new Color(0.85f, 0.25f, 0.25f);
            meleeData.maxHealth = 22;
            meleeData.damage = 9;
            meleeData.moveSpeed = 2f;
            meleeData.attackCooldown = 1f;
            meleeData.archetype = EnemyDataSO.EnemyArchetype.Melee;
            meleeData.allowMoveSpeedScaling = false;
        }

        if (rangedData == null)
        {
            rangedData = ScriptableObject.CreateInstance<EnemyDataSO>();
            rangedData.enemyName = "RangedSkirmisher";
            rangedData.enemyColor = new Color(0.35f, 0.55f, 0.95f);
            rangedData.maxHealth = 16;
            rangedData.damage = 7;
            rangedData.moveSpeed = 1.85f;
            rangedData.attackCooldown = 1.15f;
            rangedData.archetype = EnemyDataSO.EnemyArchetype.Ranged;
            rangedData.rangedAttackRange = 5.8f;
            rangedData.rangedProjectileSpeed = 9f;
            rangedData.projectileColor = new Color(1f, 0.85f, 0.2f, 1f);
            rangedData.projectileScale = 0.4f;
            rangedData.allowMoveSpeedScaling = false;
        }
    }

    private bool ValidateRuntimeConfig()
    {
        bool ok = true;

        bool hasAnyPrefab = enemyPrefab != null || meleeEnemyPrefab != null || rangedEnemyPrefab != null;
        if (!hasAnyPrefab)
        {
            Debug.LogError("[EnemySpawner] 未绑定任何敌人预制体。请至少配置 Enemy Prefab 或近战/远程预制体。", this);
            ok = false;
        }

        if (enemyPrefab != null && enemyPrefab.GetComponent<EnemyHealth>() == null)
        {
            Debug.LogError("[EnemySpawner] Enemy Prefab 缺少 EnemyHealth，无法生成敌人。", enemyPrefab);
            ok = false;
        }

        if (meleeEnemyPrefab != null && meleeEnemyPrefab.GetComponent<EnemyHealth>() == null)
        {
            Debug.LogError("[EnemySpawner] Melee Enemy Prefab 缺少 EnemyHealth。", meleeEnemyPrefab);
            ok = false;
        }

        if (rangedEnemyPrefab != null && rangedEnemyPrefab.GetComponent<EnemyHealth>() == null)
        {
            Debug.LogError("[EnemySpawner] Ranged Enemy Prefab 缺少 EnemyHealth。", rangedEnemyPrefab);
            ok = false;
        }

        return ok;
    }

    private int GetEffectiveTotalWaves()
    {
        int legacy = Mathf.Max(1, totalWaves);
        if (useWaveDataTable && waveDataTable != null && waveDataTable.Length > 0)
        {
            return Mathf.Max(legacy, waveDataTable.Length);
        }

        return legacy;
    }

    private bool TryGetWaveDataForCurrentWave(out WaveDataSO data)
    {
        data = null;
        if (!useWaveDataTable || waveDataTable == null || waveDataTable.Length == 0)
        {
            return false;
        }

        int idx = currentWave - 1;
        if (idx < 0 || idx >= waveDataTable.Length)
        {
            return false;
        }

        data = waveDataTable[idx];
        return data != null;
    }

    private void NotifyWaveProgressChanged()
    {
        int total = Mathf.Max(1, GetEffectiveTotalWaves());
        OnWaveProgressChanged?.Invoke(currentWave, total);
    }

    /// <summary>波间休整实时秒数：优先关卡资产，否则序列化默认值。</summary>
    private float GetIntermissionDurationSeconds()
    {
        if (levelDefinition != null)
        {
            return Mathf.Max(0f, levelDefinition.intermissionSeconds);
        }

        return Mathf.Max(0f, waveIntermissionSeconds);
    }

    /// <summary>单波生成阶段时长（秒，缩放时间）；可被 LevelDefinitionSO 覆盖。</summary>
    public float GetWaveSpawnDurationSeconds()
    {
        return GetWaveSpawnWindowSeconds();
    }

    /// <summary>运行时修改单波生成窗口（秒）。</summary>
    public void SetWaveSpawnDurationSeconds(float seconds)
    {
        waveSpawnDurationSeconds = Mathf.Max(0.01f, seconds);
    }

    /// <summary>相邻生成步之间的上限间隔（秒）。</summary>
    public float GetMaxSpawnGapSeconds()
    {
        return maxSpawnGapSeconds;
    }

    /// <summary>运行时调整生成步间上限，数值越小出怪越密。</summary>
    public void SetMaxSpawnGapSeconds(float seconds)
    {
        maxSpawnGapSeconds = Mathf.Clamp(seconds, 0.02f, 3f);
    }

    /// <summary>是否仍处于本波生成协程中（用于 HUD）。</summary>
    public bool IsSpawningWave()
    {
        return isSpawning;
    }

    /// <summary>本波生成阶段已用时间（秒，与 WaitForSeconds 一致的缩放时间）。</summary>
    public float GetWaveSpawnElapsedSeconds()
    {
        return isSpawning ? Mathf.Max(0f, Time.time - spawnPhaseStartTime) : 0f;
    }

    /// <summary>生成结束至清场前的交战已用时间（秒）。</summary>
    public float GetWaveCombatElapsedSeconds()
    {
        if (isSpawning || enemiesSpawnedInWave <= 0)
        {
            return 0f;
        }

        if (enemiesKilledInWave >= enemiesSpawnedInWave)
        {
            return 0f;
        }

        return Mathf.Max(0f, Time.time - combatPhaseStartTime);
    }

    /// <summary>Legacy：规划第 waveIndex（1 起）波普通怪总数（Boss 波不含小 Boss 本体）。</summary>
    public int GetPlannedGruntCountForWave(int waveIndex1Based)
    {
        int w = Mathf.Max(1, waveIndex1Based);
        int linear = enemiesPerWave + (w - 1) * enemiesPerWaveGrowth;
        int bonus = (w - 1) * enemiesPerWaveWaveIndexBonus;
        return Mathf.Max(1, linear + bonus);
    }

    /// <summary>运行时调整 Legacy 线性数量曲线。</summary>
    public void SetLinearEnemyCountCurve(int baseGruntsWave1, int extraGruntsPerWave)
    {
        enemiesPerWave = Mathf.Max(1, baseGruntsWave1);
        enemiesPerWaveGrowth = Mathf.Max(0, extraGruntsPerWave);
    }

    /// <summary>运行时调整「每波额外 (波-1)×bonus」项。</summary>
    public void SetWaveIndexEnemyBonus(int bonusPerWaveIndex)
    {
        enemiesPerWaveWaveIndexBonus = Mathf.Max(0, bonusPerWaveIndex);
    }

    private float GetWaveSpawnWindowSeconds()
    {
        if (levelDefinition != null && levelDefinition.waveSpawnDurationSeconds > 0f)
        {
            return Mathf.Max(0.01f, levelDefinition.waveSpawnDurationSeconds);
        }

        return Mathf.Max(0.01f, waveSpawnDurationSeconds);
    }

    private static float ComputeEvenSpawnInterval(int spawnCount, float windowSeconds)
    {
        if (spawnCount <= 1)
        {
            return 0f;
        }

        return Mathf.Max(0f, windowSeconds / (spawnCount - 1));
    }

    /// <summary>匀分窗口与步间上限的较小者，压低少怪波次的等待。</summary>
    private float GetCappedSpawnInterval(int totalSteps, float windowSeconds)
    {
        float even = ComputeEvenSpawnInterval(totalSteps, windowSeconds);
        if (totalSteps <= 1)
        {
            return 0f;
        }

        return Mathf.Min(even, maxSpawnGapSeconds);
    }

    /// <summary>当前波 Legacy 普通怪生成总数（Boss 波仍为小 Boss + 本值-1 小怪）。</summary>
    private int GetLegacyGruntSpawnTotal()
    {
        return GetPlannedGruntCountForWave(currentWave);
    }

    private EnemyDataSO PickLegacyMeleeTemplate()
    {
        return PickWeightedEnemyTemplate(legacyMeleeWeights, meleeData);
    }

    private EnemyDataSO PickLegacyRangedTemplate()
    {
        return PickWeightedEnemyTemplate(legacyRangedWeights, rangedData);
    }

    private static EnemyDataSO PickWeightedEnemyTemplate(LegacyEnemySpawnWeight[] weights, EnemyDataSO fallback)
    {
        if (fallback == null)
        {
            return null;
        }

        if (weights == null || weights.Length == 0)
        {
            return fallback;
        }

        float sum = 0f;
        for (int i = 0; i < weights.Length; i++)
        {
            if (weights[i].template != null && weights[i].weight > 0.0001f)
            {
                sum += weights[i].weight;
            }
        }

        if (sum < 1e-4f)
        {
            return fallback;
        }

        float r = Random.value * sum;
        for (int i = 0; i < weights.Length; i++)
        {
            if (weights[i].template == null || weights[i].weight <= 0.0001f)
            {
                continue;
            }

            r -= weights[i].weight;
            if (r <= 0f)
            {
                return weights[i].template;
            }
        }

        return fallback;
    }

    private float ResolveEnemyWorldScale(EnemyDataSO data, bool miniBoss, bool finalBoss)
    {
        float asset = Mathf.Max(0.1f, data.visualScale);
        if (finalBoss)
        {
            return asset * normalEnemyScale * finalBossScale;
        }

        if (miniBoss)
        {
            return asset * normalEnemyScale * miniBossScale;
        }

        return asset * normalEnemyScale;
    }

    private float WaveStatScale()
    {
        return 1f + (currentWave - 1) * waveStatScalePerWave;
    }

    private float RollVarianceMultiplier()
    {
        float v = statVariancePercent;
        return Random.Range(1f - v, 1f + v);
    }

    private IEnumerator SpawnWave()
    {
        isSpawning = true;
        enemiesSpawnedInWave = 0;
        enemiesKilledInWave = 0;
        activeSpawnRadius = spawnRadius;
        spawnPhaseStartTime = Time.time;
        waveSession?.NotifySpawningStarted(currentWave);

        if (TryGetWaveDataForCurrentWave(out WaveDataSO tableWave) && HasValidSpawnList(tableWave))
        {
            yield return SpawnWaveFromTable(tableWave);
            combatPhaseStartTime = Time.time;
            waveSession?.NotifyCombatReady(currentWave);
            isSpawning = false;
            yield break;
        }

        yield return SpawnWaveLegacy();
        combatPhaseStartTime = Time.time;
        waveSession?.NotifyCombatReady(currentWave);
        isSpawning = false;
    }

    private static bool HasValidSpawnList(WaveDataSO wave)
    {
        if (wave == null || wave.enemiesToSpawn == null || wave.enemiesToSpawn.Length == 0)
        {
            return false;
        }

        for (int i = 0; i < wave.enemiesToSpawn.Length; i++)
        {
            WaveDataSO.EnemySpawn e = wave.enemiesToSpawn[i];
            if (e.enemyData != null && e.count > 0)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>按 WaveDataSO 队列生成；间隔匀分于单波生成窗口（与 Legacy 一致）。</summary>
    private IEnumerator SpawnWaveFromTable(WaveDataSO tableWave)
    {
        if (tableWave.spawnRadiusOverride > 0f)
        {
            activeSpawnRadius = tableWave.spawnRadiusOverride;
        }

        int totalSteps = 0;
        for (int e = 0; e < tableWave.enemiesToSpawn.Length; e++)
        {
            WaveDataSO.EnemySpawn entry = tableWave.enemiesToSpawn[e];
            if (entry.enemyData == null || entry.count < 1)
            {
                continue;
            }

            totalSteps += entry.count;
        }

        float window = GetWaveSpawnWindowSeconds();
        float interval = GetCappedSpawnInterval(totalSteps, window);
        int stepIndex = 0;
        for (int e = 0; e < tableWave.enemiesToSpawn.Length; e++)
        {
            WaveDataSO.EnemySpawn entry = tableWave.enemiesToSpawn[e];
            if (entry.enemyData == null || entry.count < 1)
            {
                continue;
            }

            bool forceMelee = entry.enemyData.archetype == EnemyDataSO.EnemyArchetype.Melee;
            for (int k = 0; k < entry.count; k++)
            {
                if (stepIndex > 0 && interval > 0f)
                {
                    yield return new WaitForSeconds(interval);
                }

                if (TrySpawnOneEnemy(entry.enemyData, entry.asMiniBoss, entry.asFinalBoss, forceMelee))
                {
                    enemiesSpawnedInWave++;
                }

                stepIndex++;
            }
        }
    }

    private IEnumerator SpawnWaveLegacy()
    {
        int lastW = Mathf.Max(1, GetEffectiveTotalWaves());
        bool isBossInterval = bossWaveInterval > 0 && currentWave % bossWaveInterval == 0;
        bool isFinalWave = currentWave == lastW;
        bool isFinalBossCase = isFinalWave && isBossInterval;

        if (isFinalBossCase)
        {
            if (TrySpawnOneEnemy(meleeData, miniBoss: true, finalBoss: true, forceMelee: true))
            {
                enemiesSpawnedInWave = 1;
            }

            yield break;
        }

        int gruntTotal = GetLegacyGruntSpawnTotal();
        int totalSteps = gruntTotal;
        int gruntToSpawn = gruntTotal;
        if (isBossInterval)
        {
            gruntToSpawn = Mathf.Max(0, gruntTotal - 1);
        }

        float window = GetWaveSpawnWindowSeconds();
        float interval = GetCappedSpawnInterval(totalSteps, window);
        int stepsDone = 0;

        if (isBossInterval)
        {
            if (TrySpawnOneEnemy(meleeData, miniBoss: true, finalBoss: false, forceMelee: true))
            {
                enemiesSpawnedInWave++;
            }

            stepsDone++;
        }

        for (int i = 0; i < gruntToSpawn; i++)
        {
            if (stepsDone > 0 && interval > 0f)
            {
                yield return new WaitForSeconds(interval);
            }

            bool useRanged = Random.value < rangedSpawnWeight;
            EnemyDataSO tpl = useRanged ? PickLegacyRangedTemplate() : PickLegacyMeleeTemplate();
            if (tpl == null)
            {
                tpl = useRanged ? rangedData : meleeData;
            }

            if (TrySpawnOneEnemy(tpl, miniBoss: false, finalBoss: false, forceMelee: tpl.archetype == EnemyDataSO.EnemyArchetype.Melee))
            {
                enemiesSpawnedInWave++;
            }

            stepsDone++;
        }
    }

    /// <summary>避免 insideUnitCircle 为零时 normalized 落在原点；坐标相对本 Spawner 世界位置。</summary>
    private Vector2 RandomSpawnOffsetOnRing()
    {
        Vector2 v = Random.insideUnitCircle;
        if (v.sqrMagnitude < 1e-6f)
        {
            float a = Random.Range(0f, Mathf.PI * 2f);
            v = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
        }
        else
        {
            v.Normalize();
        }

        return v * activeSpawnRadius;
    }

    private Sprite ResolveSpawnPortraitSprite(EnemyDataSO data, bool miniBoss, bool finalBoss)
    {
        if (finalBoss && finalBossPortraitSprite != null)
        {
            return finalBossPortraitSprite;
        }

        if (miniBoss && !finalBoss && miniBossPortraitSprite != null)
        {
            return miniBossPortraitSprite;
        }

        return data != null ? data.enemySprite : null;
    }

    /// <summary>成功生成并注册死亡回调则返回 true。</summary>
    private bool TrySpawnOneEnemy(EnemyDataSO data, bool miniBoss, bool finalBoss, bool forceMelee)
    {
        if (data == null)
        {
            return false;
        }

        bool isRanged = !forceMelee && data.archetype == EnemyDataSO.EnemyArchetype.Ranged;
        GameObject prefabToUse = ResolveEnemyPrefab(isRanged);
        if (prefabToUse == null)
        {
            return false;
        }

        Vector2 worldPos2 = (Vector2)transform.position + RandomSpawnOffsetOnRing();
        Vector3 spawnPosition = new Vector3(worldPos2.x, worldPos2.y, transform.position.z);

        GameObject enemy;
        if (useEnemyPooling)
        {
            enemy = GetOrCreateEnemyPool(prefabToUse).Get(spawnPosition, Quaternion.identity);
        }
        else
        {
            enemy = Instantiate(prefabToUse, spawnPosition, Quaternion.identity);
            enemy.SetActive(true);
        }

        float v = RollVarianceMultiplier();
        float s = WaveStatScale();

        int regH = Mathf.Max(1, Mathf.RoundToInt(data.maxHealth * v * s * data.hpMultiplier));
        int regD = Mathf.Max(1, Mathf.RoundToInt(data.damage * v * s * data.damageMultiplier));
        int hp = regH;
        int dmg = regD;

        if (miniBoss && !finalBoss)
        {
            hp = Mathf.Max(1, Mathf.RoundToInt(regH * bossStatMultiplier));
            dmg = Mathf.Max(1, Mathf.RoundToInt(regD * bossStatMultiplier));
        }
        else if (finalBoss)
        {
            int miniHp = Mathf.Max(1, Mathf.RoundToInt(regH * bossStatMultiplier));
            hp = Mathf.Max(1, Mathf.RoundToInt(miniHp * finalBossHpMultiplier));
            dmg = Mathf.Max(1, Mathf.RoundToInt(regD * bossStatMultiplier));
        }

        float moveSpd = data.moveSpeed * data.moveSpeedMultiplier;
        if (data.allowMoveSpeedScaling)
        {
            moveSpd *= 1f + (currentWave - 1) * 0.02f;
        }

        float attackCd = Mathf.Max(0.05f, data.attackCooldown * data.attackCooldownMultiplier);

        EnemyHealth eh = enemy.GetComponent<EnemyHealth>();
        if (eh == null)
        {
            Debug.LogWarning("[EnemySpawner] 敌人预制体缺少 EnemyHealth，已丢弃本次实例。请使用完整局内敌人预制体。", prefabToUse);
            ReleaseOrDestroyEnemyInstance(enemy);
            return false;
        }

        enemy.transform.localScale = Vector3.one * ResolveEnemyWorldScale(data, miniBoss, finalBoss);
        eh.ConfigureSpawn(hp, data.armorFlat, data.experienceReward, data.healDropChanceMultiplier);
        eh.OnDeath += OnEnemyDeath;

        EnemyController ec = enemy.GetComponent<EnemyController>();
        if (ec != null)
        {
            ec.ConfigureRuntime(dmg, moveSpd, attackCd, isRanged);
        }

        EnemyRangedAttack existingRa = enemy.GetComponent<EnemyRangedAttack>();
        if (isRanged)
        {
            EnemyRangedAttack ra = existingRa != null ? existingRa : enemy.AddComponent<EnemyRangedAttack>();
            ra.ConfigureRanged(
                dmg,
                data.rangedAttackRange,
                attackCd,
                data.rangedProjectileSpeed,
                data.projectileSprite,
                data.projectileColor,
                data.projectileScale);
        }
        else if (existingRa != null)
        {
            Destroy(existingRa);
        }

        SpriteRenderer sr = enemy.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.enabled = true;
            Color c = data.enemyColor;
            Sprite portrait = ResolveSpawnPortraitSprite(data, miniBoss, finalBoss);

            if (portrait != null)
            {
                sr.sprite = portrait;
            }
            else
            {
                sr.sprite = ProceduralSpriteLibrary.GetEnemyBody(isRanged);
            }

            c.a = Mathf.Max(0.2f, c.a);

            if (finalBoss)
            {
                c = Color.Lerp(c, finalBossTint, 0.65f);
            }
            else if (miniBoss)
            {
                c = Color.Lerp(c, miniBossTint, 0.55f);
            }

            sr.color = c;
            sr.sortingOrder = Mathf.Max(sr.sortingOrder, 1);
        }

        EnemyRuntimeProfile profile = enemy.GetComponent<EnemyRuntimeProfile>();
        if (profile == null)
        {
            profile = enemy.AddComponent<EnemyRuntimeProfile>();
        }

        profile.SetProfile(miniBoss || finalBoss, finalBoss, isRanged, currentWave, data.behaviorKind);
        return true;
    }

    private void ReleaseOrDestroyEnemyInstance(GameObject enemy)
    {
        if (enemy == null)
        {
            return;
        }

        if (enemy.TryGetComponent(out PooledEntity pe) && pe.IsPooled)
        {
            pe.ReturnToPool();
        }
        else
        {
            Destroy(enemy);
        }
    }

    private GameObject ResolveEnemyPrefab(bool isRanged)
    {
        if (isRanged)
        {
            return rangedEnemyPrefab != null ? rangedEnemyPrefab : enemyPrefab;
        }

        return meleeEnemyPrefab != null ? meleeEnemyPrefab : enemyPrefab;
    }

    private void OnEnemyDeath()
    {
        enemiesKilledInWave++;

        if (!isSpawning && enemiesKilledInWave >= enemiesSpawnedInWave)
        {
            StartCoroutine(WaveCompleteCoroutine());
        }
    }

    private IEnumerator WaveCompleteCoroutine()
    {
        int finishedWave = currentWave;
        OnWaveCleared?.Invoke(finishedWave);

        int lastWave = Mathf.Max(1, GetEffectiveTotalWaves());
        if (GameManager.Instance != null && finishedWave >= lastWave)
        {
            waveSession?.NotifyVictoryPhase();
            GameManager.Instance.SetVictory();
            yield break;
        }

        float pause = GetIntermissionDurationSeconds();
        waveSession?.NotifyIntermission(finishedWave, pause);
        if (pause > 0f)
        {
            yield return new WaitForSecondsRealtime(pause);
        }

        currentWave++;
        NotifyWaveProgressChanged();
        StartCoroutine(SpawnWave());
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, spawnRadius);
    }

    private void OnValidate()
    {
        if (enemyPrefab != null && enemyPrefab.GetComponent<EnemyHealth>() == null)
        {
            Debug.LogWarning("[EnemySpawner] Enemy Prefab 上未找到 EnemyHealth，波次生成会失败。", this);
        }

        if (meleeEnemyPrefab != null && meleeEnemyPrefab.GetComponent<EnemyHealth>() == null)
        {
            Debug.LogWarning("[EnemySpawner] Melee Enemy Prefab 上未找到 EnemyHealth，波次生成会失败。", this);
        }

        if (rangedEnemyPrefab != null && rangedEnemyPrefab.GetComponent<EnemyHealth>() == null)
        {
            Debug.LogWarning("[EnemySpawner] Ranged Enemy Prefab 上未找到 EnemyHealth，波次生成会失败。", this);
        }
    }
}
