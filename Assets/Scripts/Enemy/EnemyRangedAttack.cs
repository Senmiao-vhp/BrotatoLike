using UnityEngine;

/// <summary>
/// 远程：与玩家距离在射程内则按冷却发射直线弹体；与 EnemyController 近战互斥。
/// </summary>
[RequireComponent(typeof(EnemyController))]
public class EnemyRangedAttack : MonoBehaviour
{
    [SerializeField] private float attackRange = 5.5f;
    [SerializeField] private float attackCooldown = 1.2f;
    [SerializeField] private float projectileSpeed = 9f;
    [SerializeField] private int damage = 8;
    [SerializeField] private Sprite projectileSprite;
    [SerializeField] private Color projectileColor = new Color(1f, 0.85f, 0.2f, 1f);
    [SerializeField] private float projectileScale = 0.4f;

    private Transform playerTransform;
    private float lastShotTime;

    private void Awake()
    {
        playerTransform = GameObject.FindWithTag("Player")?.transform;
    }

    private void Start()
    {
        // 生成顺序下 Awake 可能早于 Player 激活，此处再绑一次
        if (playerTransform == null)
        {
            playerTransform = GameObject.FindWithTag("Player")?.transform;
        }
    }

    /// <summary>与生成管线一致的伤害数值。</summary>
    public void ConfigureRanged(int dmg, float range, float cooldown, float projSpeed, Sprite projSprite, Color projColor, float projScale)
    {
        damage = Mathf.Max(1, dmg);
        attackRange = Mathf.Max(0.5f, range);
        attackCooldown = Mathf.Max(0.2f, cooldown);
        projectileSpeed = Mathf.Max(1f, projSpeed);
        projectileSprite = projSprite;
        projectileColor = projColor;
        projectileColor.a = Mathf.Max(0.2f, projectileColor.a);
        projectileScale = Mathf.Max(0.05f, projScale);
    }

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsWorldPaused())
        {
            return;
        }

        if (playerTransform == null)
        {
            playerTransform = GameObject.FindWithTag("Player")?.transform;
            if (playerTransform == null)
            {
                return;
            }
        }

        float d = Vector2.Distance(transform.position, playerTransform.position);
        if (d > attackRange)
        {
            return;
        }

        if (Time.time - lastShotTime < attackCooldown)
        {
            return;
        }

        Fire();
        lastShotTime = Time.time;
    }

    private void Fire()
    {
        Vector2 dir = (Vector2)playerTransform.position - (Vector2)transform.position;
        if (EnemyProjectilePool.Instance != null)
        {
            EnemyProjectilePool.Instance.Spawn(
                transform.position,
                gameObject.layer,
                dir,
                projectileSpeed,
                damage,
                projectileSprite,
                projectileColor,
                projectileScale);
            return;
        }

        GameObject proj = new GameObject("EnemyProjectile");
        proj.transform.position = transform.position;
        proj.layer = gameObject.layer;
        var rb = proj.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.gravityScale = 0f;
        var col = proj.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.14f;
        var sr = proj.AddComponent<SpriteRenderer>();
        sr.sprite = projectileSprite != null ? projectileSprite : EnemyProjectileVisuals.WhiteDotSprite;
        sr.color = projectileColor;
        sr.sortingOrder = 5;
        var ep = proj.AddComponent<EnemyProjectile>();
        ep.Init(dir, projectileSpeed, damage);
        proj.transform.localScale = new Vector3(projectileScale, projectileScale, 1f);
    }
}
