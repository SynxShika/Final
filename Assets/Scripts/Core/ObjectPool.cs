using System.Collections.Generic;
using UnityEngine;

public class ObjectPool<T> where T : Component
{
    private readonly T prefab;
    private readonly Transform parent;
    private readonly Stack<T> free = new Stack<T>();

    public int TotalCreated { get; private set; }

    public ObjectPool(T prefab, Transform parent, int prewarm)
    {
        this.prefab = prefab;
        this.parent = parent;
        for (int i = 0; i < prewarm; i++)
        {
            T item = Create();
            item.gameObject.SetActive(false);
            free.Push(item);
        }
    }

    private T Create()
    {
        TotalCreated++;
        return Object.Instantiate(prefab, parent);
    }

    public T Get(Vector3 position)
    {
        T item = free.Count > 0 ? free.Pop() : Create();
        item.transform.position = position;
        item.gameObject.SetActive(true);
        return item;
    }

    public void Release(T item)
    {
        if (!item.gameObject.activeSelf) return;
        item.gameObject.SetActive(false);
        free.Push(item);
    }
}
