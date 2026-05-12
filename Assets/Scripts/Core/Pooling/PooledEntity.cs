using UnityEngine;

/// <summary>
/// 标记池化实例并归还；无池时 ReturnToPool 退化为 Destroy。
/// </summary>
public sealed class PooledEntity : MonoBehaviour
{
    private SimpleGameObjectPool ownerPool;

    public bool IsPooled => ownerPool != null;

    public void Bind(SimpleGameObjectPool pool)
    {
        ownerPool = pool;
    }

    public void ReturnToPool()
    {
        if (ownerPool == null)
        {
            Destroy(gameObject);
        }
        else
        {
            ownerPool.Release(gameObject);
        }
    }
}
