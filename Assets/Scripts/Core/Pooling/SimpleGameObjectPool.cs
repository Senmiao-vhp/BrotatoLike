using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 通用 GameObject 池：Instantiate 原型、复用时 SetActive。
/// </summary>
public sealed class SimpleGameObjectPool
{
    private readonly GameObject prefab;
    private readonly Transform parent;
    private readonly Stack<GameObject> stack = new Stack<GameObject>(24);

    public SimpleGameObjectPool(GameObject prefab, Transform parent)
    {
        this.prefab = prefab;
        this.parent = parent;
    }

    private GameObject CreateInstance()
    {
        GameObject go = Object.Instantiate(prefab, parent);
        go.name = prefab.name + "_Pooled";
        go.SetActive(false);
        PooledEntity pe = go.GetComponent<PooledEntity>();
        if (pe == null)
        {
            pe = go.AddComponent<PooledEntity>();
        }

        pe.Bind(this);
        return go;
    }

    public GameObject Get(Vector3 worldPosition, Quaternion rotation)
    {
        GameObject go = stack.Count > 0 ? stack.Pop() : CreateInstance();
        Transform t = go.transform;
        t.SetPositionAndRotation(worldPosition, rotation);
        go.SetActive(true);
        return go;
    }

    public void Release(GameObject instance)
    {
        if (instance == null)
        {
            return;
        }

        instance.SetActive(false);
        instance.transform.SetParent(parent);
        stack.Push(instance);
    }
}
