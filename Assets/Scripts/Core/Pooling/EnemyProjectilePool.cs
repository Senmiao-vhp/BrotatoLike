using UnityEngine;

/// <summary>
/// 远程敌人弹体池：场景外单例，减少 Instantiate/Destroy。
/// </summary>
public sealed class EnemyProjectilePool : MonoBehaviour
{
    public static EnemyProjectilePool Instance { get; private set; }

    private GameObject template;
    private SimpleGameObjectPool pool;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void EnsureExists()
    {
        if (Instance != null)
        {
            return;
        }

        GameObject root = new GameObject("EnemyProjectilePool");
        DontDestroyOnLoad(root);
        root.AddComponent<EnemyProjectilePool>();
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        BuildTemplate();
        pool = new SimpleGameObjectPool(template, transform);
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void BuildTemplate()
    {
        template = new GameObject("_EnemyProjectileTemplate");
        template.transform.SetParent(transform, false);
        template.SetActive(false);
        Rigidbody2D rb = template.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.gravityScale = 0f;
        CircleCollider2D col = template.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.14f;
        SpriteRenderer sr = template.AddComponent<SpriteRenderer>();
        sr.sprite = EnemyProjectileVisuals.WhiteDotSprite;
        sr.sortingOrder = 5;
        template.AddComponent<EnemyProjectile>();
    }

    /// <summary>从池中取出并初始化弹体。</summary>
    public void Spawn(
        Vector3 position,
        int layer,
        Vector2 direction,
        float speed,
        int damage,
        Sprite projectileSprite,
        Color projectileColor,
        float projectileScale)
    {
        if (pool == null)
        {
            return;
        }

        GameObject proj = pool.Get(position, Quaternion.identity);
        proj.layer = layer;
        EnemyProjectile ep = proj.GetComponent<EnemyProjectile>();
        ep.AssignHomePool(pool);
        ep.Init(direction, speed, damage);
        SpriteRenderer sr = proj.GetComponent<SpriteRenderer>();
        sr.sprite = projectileSprite != null ? projectileSprite : EnemyProjectileVisuals.WhiteDotSprite;
        sr.color = projectileColor;
        sr.sortingOrder = 5;
        proj.transform.localScale = new Vector3(projectileScale, projectileScale, 1f);
        Rigidbody2D rb = proj.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.velocity = Vector2.zero;
        }
    }
}
