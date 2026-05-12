using UnityEngine;

/// <summary>
/// 子物体触发器：按 PlayerRuntimeStats 半径吸附 WorldPickupDrop。
/// </summary>
[RequireComponent(typeof(CircleCollider2D))]
public class PlayerMagnetZone : MonoBehaviour
{
    private CircleCollider2D circle;
    private PlayerRuntimeStats stats;
    private Transform owner;

    private void Awake()
    {
        owner = transform.parent != null ? transform.parent : transform;
        stats = owner.GetComponent<PlayerRuntimeStats>();
        circle = GetComponent<CircleCollider2D>();
        circle.isTrigger = true;
        if (GetComponent<Rigidbody2D>() == null)
        {
            Rigidbody2D rb = gameObject.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.gravityScale = 0f;
        }

        transform.localPosition = Vector3.zero;
    }

    private void OnEnable()
    {
        if (stats == null)
        {
            stats = owner.GetComponent<PlayerRuntimeStats>();
        }

        if (stats != null)
        {
            stats.OnStatsChanged += RefreshRadius;
        }

        RefreshRadius();
    }

    private void OnDisable()
    {
        if (stats != null)
        {
            stats.OnStatsChanged -= RefreshRadius;
        }
    }

    /// <summary>角色属性或升级卡变更后刷新碰撞半径。</summary>
    public void RefreshRadius()
    {
        if (stats == null)
        {
            stats = owner.GetComponent<PlayerRuntimeStats>();
        }

        if (stats != null && circle != null)
        {
            circle.radius = stats.EvaluatePickupTriggerRadius();
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        WorldPickupDrop drop = other.GetComponent<WorldPickupDrop>();
        if (drop == null)
        {
            return;
        }

        drop.ApplyMagnetPull(owner, 14f);
    }
}
