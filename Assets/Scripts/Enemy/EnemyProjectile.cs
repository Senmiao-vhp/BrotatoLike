using UnityEngine;

/// <summary>
/// 远程敌人直线弹体；支持对象池归还。
/// </summary>
public class EnemyProjectile : MonoBehaviour
{
    private Vector2 direction = Vector2.right;
    private float speed = 10f;
    private int damage = 5;
    private float lifeSeconds = 4f;
    private const float HitRadius = 0.28f;
    private bool consumed;
    private SimpleGameObjectPool homePool;

    public void AssignHomePool(SimpleGameObjectPool pool)
    {
        homePool = pool;
    }

    public void Init(Vector2 dir, float spd, int dmg)
    {
        consumed = false;
        lifeSeconds = 4f;
        direction = dir.sqrMagnitude > 0.0001f ? dir.normalized : Vector2.right;
        speed = Mathf.Max(0.5f, spd);
        damage = Mathf.Max(1, dmg);
    }

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsWorldPaused())
        {
            return;
        }

        transform.position += (Vector3)(direction * speed * Time.deltaTime);
        lifeSeconds -= Time.deltaTime;
        if (lifeSeconds <= 0f)
        {
            RecycleSelf();
        }
    }

    private void FixedUpdate()
    {
        if (consumed)
        {
            return;
        }

        if (GameManager.Instance != null && GameManager.Instance.IsWorldPaused())
        {
            return;
        }

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, HitRadius);
        for (int i = 0; i < hits.Length; i++)
        {
            Collider2D h = hits[i];
            if (h != null && h.CompareTag("Player"))
            {
                TryDamagePlayer(h);
                break;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (consumed)
        {
            return;
        }

        if (!other.CompareTag("Player"))
        {
            return;
        }

        TryDamagePlayer(other);
    }

    private void TryDamagePlayer(Collider2D other)
    {
        if (consumed)
        {
            return;
        }

        consumed = true;
        PlayerHealth hp = other.GetComponent<PlayerHealth>();
        if (hp != null)
        {
            hp.TakeDamage(damage);
        }

        RecycleSelf();
    }

    private void RecycleSelf()
    {
        if (homePool != null)
        {
            homePool.Release(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
