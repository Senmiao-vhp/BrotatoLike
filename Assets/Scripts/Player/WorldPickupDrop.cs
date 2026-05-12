using UnityEngine;

/// <summary>
/// 局内掉落物：经验球或血包；玩家触碰后立即生效；池化实例经 PooledEntity 归还。
/// </summary>
public class WorldPickupDrop : MonoBehaviour
{
    private enum DropType
    {
        Experience,
        Heal
    }

    [SerializeField] private DropType dropType = DropType.Experience;
    [SerializeField] private int amount = 1;

    public void ConfigureExperience(int expAmount)
    {
        dropType = DropType.Experience;
        amount = Mathf.Max(1, expAmount);
    }

    public void ConfigureHeal(int healAmount)
    {
        dropType = DropType.Heal;
        amount = Mathf.Max(1, healAmount);
    }

    /// <summary>磁铁区域每帧拉近掉落物。</summary>
    public void ApplyMagnetPull(Transform target, float speedPerSecond)
    {
        if (target == null)
        {
            return;
        }

        transform.position = Vector2.MoveTowards(
            transform.position,
            target.position,
            speedPerSecond * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        if (dropType == DropType.Experience)
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.AddExperience(amount);
            }
        }
        else
        {
            PlayerHealth hp = other.GetComponent<PlayerHealth>();
            if (hp != null)
            {
                hp.Heal(amount);
            }
        }

        if (TryGetComponent<PooledEntity>(out PooledEntity pe) && pe.IsPooled)
        {
            pe.ReturnToPool();
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
