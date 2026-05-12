using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 20;

    [Header("Drop Settings")]
    [Range(0f, 1f)]
    [SerializeField] private float healthPackDropChance = 0.22f;
    [SerializeField] private int smallHealthPack = 30;
    [SerializeField] private int mediumHealthPack = 50;
    [SerializeField] private int largeHealthPack = 100;
    [SerializeField] private float smallPackWeight = 0.6f;
    [SerializeField] private float mediumPackWeight = 0.3f;
    [SerializeField] private float largePackWeight = 0.1f;

    private int currentHealth;
    private int armorFlat;
    private int experienceOrbs = 1;
    private float healDropChanceScale = 1f;

    public event System.Action OnDeath;
    public event System.Action<int, int> OnHealthChanged;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    /// <summary>生成后覆盖生命、护甲与掉落参数（同帧于 Awake 之后调用）。</summary>
    public void ConfigureSpawn(int maxHp, int armor = 0, int expReward = 1, float healChanceScale = 1f)
    {
        maxHealth = Mathf.Max(1, maxHp);
        armorFlat = Mathf.Max(0, armor);
        experienceOrbs = Mathf.Max(1, expReward);
        healDropChanceScale = Mathf.Max(0f, healChanceScale);
        currentHealth = maxHealth;
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    public void TakeDamage(int damage)
    {
        int dealt = Mathf.Max(1, damage - armorFlat);
        currentHealth = Mathf.Max(0, currentHealth - dealt);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        EnemyRuntimeProfile profile = GetComponent<EnemyRuntimeProfile>();
        bool isBoss = profile != null && profile.IsBoss;

        if (isBoss)
        {
            // 关底 Boss：仅触发清波通关，不弹升级选卡、不按 Boss 规则强制升一级
            bool isFinalBoss = profile != null && profile.IsFinalBoss;
            if (!isFinalBoss)
            {
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.ForceLevelUpKeepExperience(1);
                }

                if (LevelUpManager.Instance != null)
                {
                    LevelUpManager.Instance.OpenLevelUpSelection();
                }
            }
        }
        else
        {
            SpawnNormalEnemyDrop();
        }

        OnDeath?.Invoke();

        if (TryGetComponent(out PooledEntity pe) && pe.IsPooled)
        {
            if (EnemySpawner.Instance != null)
            {
                EnemySpawner.Instance.UnregisterEnemyFromSpawner(this);
            }

            pe.ReturnToPool();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void SpawnNormalEnemyDrop()
    {
        Vector3 pos = transform.position;
        float packChance = Mathf.Clamp01(healthPackDropChance * healDropChanceScale);
        if (Random.value < packChance)
        {
            int heal = RollHealthPackValue();
            if (WorldPickupPool.Instance != null)
            {
                WorldPickupPool.Instance.SpawnHeal(pos, heal);
            }
            else
            {
                SpawnHealthPackDropLegacy(pos, heal);
            }
        }
        else
        {
            if (WorldPickupPool.Instance != null)
            {
                WorldPickupPool.Instance.SpawnExperience(pos, experienceOrbs);
            }
            else
            {
                SpawnExperienceDropLegacy(pos, experienceOrbs);
            }
        }
    }

    private int RollHealthPackValue()
    {
        float sum = Mathf.Max(0.01f, smallPackWeight + mediumPackWeight + largePackWeight);
        float r = Random.value * sum;
        if (r < smallPackWeight)
        {
            return smallHealthPack;
        }

        r -= smallPackWeight;
        if (r < mediumPackWeight)
        {
            return mediumHealthPack;
        }

        return largeHealthPack;
    }

    private static void SpawnExperienceDropLegacy(Vector3 pos, int expAmount)
    {
        GameObject go = CreateDropBase("ExpDrop", pos);
        var drop = go.AddComponent<WorldPickupDrop>();
        drop.ConfigureExperience(expAmount);
        var sr = go.GetComponent<SpriteRenderer>();
        sr.color = new Color(0.45f, 0.85f, 1f, 1f);
        go.transform.localScale = new Vector3(0.32f, 0.32f, 1f);
    }

    private static void SpawnHealthPackDropLegacy(Vector3 pos, int healAmount)
    {
        GameObject go = CreateDropBase("HealthPackDrop", pos);
        var drop = go.AddComponent<WorldPickupDrop>();
        drop.ConfigureHeal(healAmount);
        var sr = go.GetComponent<SpriteRenderer>();
        sr.color = healAmount >= 100
            ? new Color(1f, 0.35f, 0.35f, 1f)
            : (healAmount >= 50 ? new Color(1f, 0.55f, 0.55f, 1f) : new Color(1f, 0.72f, 0.72f, 1f));
        go.transform.localScale = healAmount >= 100
            ? new Vector3(0.52f, 0.52f, 1f)
            : (healAmount >= 50 ? new Vector3(0.44f, 0.44f, 1f) : new Vector3(0.36f, 0.36f, 1f));
    }

    private static GameObject CreateDropBase(string name, Vector3 pos)
    {
        GameObject go = new GameObject(name);
        go.transform.position = pos;
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = EnemyProjectileVisuals.WhiteDotSprite;
        sr.sortingOrder = 7;

        var col = go.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.55f;
        return go;
    }
}
