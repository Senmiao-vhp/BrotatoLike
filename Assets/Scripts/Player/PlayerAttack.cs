using System.Collections;
using UnityEngine;

/// <summary>
/// 玩家武器：由 WeaponDataSO 选择策略，伤害/冷却经 PlayerRuntimeStats 管线。
/// </summary>
public class PlayerAttack : MonoBehaviour, IPlayerWeaponDriver
{
    [Header("武器数据（优先于下方 Legacy 字段）")]
    [SerializeField] private WeaponDataSO weaponData;

    [Header("Legacy（Weapon Data 为空时使用）")]
    [SerializeField] private float attackRange = 2f;
    [SerializeField] private float attackCooldown = 0.5f;
    [SerializeField] private int damage = 10;

    [Header("命中表现（与敌人远程白点弹体同风格，无碰撞、不伤血）")]
    [SerializeField] private float meleeVisualSpeed = 9f;
    [SerializeField] private float meleeVisualScale = 0.4f;
    [SerializeField] private Color meleeVisualColor = new Color(1f, 0.85f, 0.2f, 1f);

    /// <summary>占位弹体与敌人重合判定半径（无伤害，仅占位消散）。</summary>
    private const float MeleeTracerHitRadiusWorld = 0.22f;

    [Header("运行时 Inspector")]
    [SerializeField] private int inspectorEffectiveDamage;
    [SerializeField] private float inspectorEffectiveCooldown;

    private float lastAttackTime;
    private SpriteRenderer spriteRenderer;
    private PlayerRuntimeStats runtimeStats;
    private PlayerHealth playerHealth;
    private IPlayerAttackStrategy attackStrategy;

    Transform IPlayerWeaponDriver.OwnerTransform => transform;

    PlayerRuntimeStats IPlayerWeaponDriver.Stats => runtimeStats;

    PlayerHealth IPlayerWeaponDriver.OwnerHealth => playerHealth;

    float IPlayerWeaponDriver.BaseDamage => weaponData != null ? weaponData.baseDamage : damage;

    float IPlayerWeaponDriver.AttackRange =>
        (weaponData != null ? weaponData.attackRange : attackRange) *
        (runtimeStats != null ? runtimeStats.EvaluateAttackRangeMultiplier() : 1f);

    float IPlayerWeaponDriver.AttackCooldown => weaponData != null ? weaponData.attackCooldown : attackCooldown;

    float IPlayerWeaponDriver.LastAttackTime
    {
        get => lastAttackTime;
        set => lastAttackTime = value;
    }

    SpriteRenderer IPlayerWeaponDriver.SpriteRenderer => spriteRenderer;

    bool IPlayerWeaponDriver.IsWorldPaused =>
        GameManager.Instance != null && GameManager.Instance.IsWorldPaused();

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        runtimeStats = GetComponent<PlayerRuntimeStats>();
        playerHealth = GetComponent<PlayerHealth>();
        attackStrategy = ResolveStrategy();
    }

    private void Start()
    {
        if (runtimeStats == null)
        {
            runtimeStats = GetComponent<PlayerRuntimeStats>();
        }

        if (playerHealth == null)
        {
            playerHealth = GetComponent<PlayerHealth>();
        }

        attackStrategy = ResolveStrategy();
    }

    private IPlayerAttackStrategy ResolveStrategy()
    {
        if (weaponData != null && weaponData.strategyKind != PlayerAttackStrategyKind.MeleeOverlap)
        {
            Debug.LogWarning("[PlayerAttack] 未实现的策略，回退 MeleeOverlap。", weaponData);
        }

        return MeleeOverlapPlayerAttackStrategy.Instance;
    }

    private void Update()
    {
        if (attackStrategy != null)
        {
            attackStrategy.Tick(this);
        }
    }

    private void LateUpdate()
    {
        if (!Application.isPlaying)
        {
            return;
        }

        inspectorEffectiveDamage = runtimeStats != null
            ? runtimeStats.EvaluateDamage(Mathf.RoundToInt(((IPlayerWeaponDriver)this).BaseDamage))
            : Mathf.RoundToInt(((IPlayerWeaponDriver)this).BaseDamage);
        inspectorEffectiveCooldown = runtimeStats != null
            ? runtimeStats.EvaluateAttackCooldown(((IPlayerWeaponDriver)this).AttackCooldown)
            : ((IPlayerWeaponDriver)this).AttackCooldown;
    }

    /// <summary>命中触发：直线小弹体飞向目标（同狙击手默认白点+配色），非剑气范围技。</summary>
    public void TriggerAttackFlash(Vector2 worldDirFromPlayer)
    {
        Vector2 dir = worldDirFromPlayer.sqrMagnitude > 1e-8f ? worldDirFromPlayer.normalized : Vector2.right;
        StartCoroutine(PlayMeleeDotTracer(dir));
    }

    /// <summary>白点沿 dir 平移，距离取攻击范围略外扩；世界暂停时不推进。</summary>
    private IEnumerator PlayMeleeDotTracer(Vector2 dir)
    {
        float range = Mathf.Max(0.2f, ((IPlayerWeaponDriver)this).AttackRange);
        float maxDist = range * 1.15f;
        float spawnPush = Mathf.Clamp(range * 0.055f, 0.065f, 0.28f);
        GameObject vfx = new GameObject("PlayerMeleeTracer");
        Vector2 spawn = transform.position + (Vector3)(dir * spawnPush);
        vfx.transform.position = spawn;
        float traveled = spawnPush;
        vfx.transform.localScale = new Vector3(meleeVisualScale, meleeVisualScale, 1f);
        SpriteRenderer sr = vfx.AddComponent<SpriteRenderer>();
        sr.sprite = EnemyProjectileVisuals.WhiteDotSprite;
        sr.color = meleeVisualColor;
        if (spriteRenderer != null)
        {
            sr.sortingLayerID = spriteRenderer.sortingLayerID;
            sr.sortingOrder = spriteRenderer.sortingOrder + 5;
        }
        else
        {
            sr.sortingOrder = 6;
        }

        Color c0 = sr.color;
        while (traveled < maxDist)
        {
            if (GameManager.Instance == null || !GameManager.Instance.IsWorldPaused())
            {
                float step = Mathf.Max(0.5f, meleeVisualSpeed) * Time.deltaTime;
                vfx.transform.position += (Vector3)(dir * step);
                traveled += step;

                Collider2D[] hits = Physics2D.OverlapCircleAll(vfx.transform.position, MeleeTracerHitRadiusWorld);
                for (int hi = 0; hi < hits.Length; hi++)
                {
                    if (hits[hi] != null && hits[hi].CompareTag("Enemy"))
                    {
                        Destroy(vfx);
                        yield break;
                    }
                }

                float k = traveled / maxDist;
                sr.color = new Color(c0.r, c0.g, c0.b, c0.a * (1f - k * k));
            }

            yield return null;
        }

        Destroy(vfx);
    }

    private void OnDrawGizmosSelected()
    {
        float r = weaponData != null ? weaponData.attackRange : attackRange;
        if (runtimeStats == null)
        {
            runtimeStats = GetComponent<PlayerRuntimeStats>();
        }

        if (runtimeStats != null)
        {
            r *= runtimeStats.EvaluateAttackRangeMultiplier();
        }

        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, r);
    }
}
