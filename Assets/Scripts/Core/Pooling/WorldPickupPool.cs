using UnityEngine;

/// <summary>
/// 经验球与血包池化生成，与 WorldPickupDrop + PooledEntity 配合归还。
/// </summary>
public sealed class WorldPickupPool : MonoBehaviour
{
    public static WorldPickupPool Instance { get; private set; }

    private GameObject template;
    private SimpleGameObjectPool pool;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void EnsureExists()
    {
        if (Instance != null)
        {
            return;
        }

        GameObject root = new GameObject("WorldPickupPool");
        DontDestroyOnLoad(root);
        root.AddComponent<WorldPickupPool>();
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
        template = new GameObject("_WorldPickupTemplate");
        template.transform.SetParent(transform, false);
        template.SetActive(false);
        SpriteRenderer sr = template.AddComponent<SpriteRenderer>();
        sr.sprite = EnemyProjectileVisuals.WhiteDotSprite;
        sr.sortingOrder = 7;
        CircleCollider2D col = template.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.55f;
        template.AddComponent<WorldPickupDrop>();
    }

    public void SpawnExperience(Vector3 position, int expAmount)
    {
        if (pool == null)
        {
            return;
        }

        GameObject go = pool.Get(position, Quaternion.identity);
        WorldPickupDrop drop = go.GetComponent<WorldPickupDrop>();
        drop.ConfigureExperience(expAmount);
        ApplyExpVisual(go.transform, expAmount);
    }

    public void SpawnHeal(Vector3 position, int healAmount)
    {
        if (pool == null)
        {
            return;
        }

        GameObject go = pool.Get(position, Quaternion.identity);
        WorldPickupDrop drop = go.GetComponent<WorldPickupDrop>();
        drop.ConfigureHeal(healAmount);
        ApplyHealVisual(go.transform, healAmount);
    }

    private static void ApplyExpVisual(Transform t, int expAmount)
    {
        SpriteRenderer sr = t.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.color = new Color(0.45f, 0.85f, 1f, 1f);
        }

        t.localScale = new Vector3(0.32f, 0.32f, 1f);
    }

    private static void ApplyHealVisual(Transform t, int healAmount)
    {
        SpriteRenderer sr = t.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.color = healAmount >= 100
                ? new Color(1f, 0.35f, 0.35f, 1f)
                : (healAmount >= 50 ? new Color(1f, 0.55f, 0.55f, 1f) : new Color(1f, 0.72f, 0.72f, 1f));
        }

        t.localScale = healAmount >= 100
            ? new Vector3(0.52f, 0.52f, 1f)
            : (healAmount >= 50 ? new Vector3(0.44f, 0.44f, 1f) : new Vector3(0.36f, 0.36f, 1f));
    }
}
