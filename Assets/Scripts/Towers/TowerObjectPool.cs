using System.Collections.Generic;
using UnityEngine;

public static class TowerObjectPool
{
    private static readonly Dictionary<GameObject, Queue<GameObject>> pooledObjects = new Dictionary<GameObject, Queue<GameObject>>();

    public static GameObject Spawn(GameObject prefab, Vector3 position, Quaternion rotation, Transform parent)
    {
        if (prefab == null)
        {
            return null;
        }

        Queue<GameObject> queue;
        GameObject instance = null;

        if (pooledObjects.TryGetValue(prefab, out queue))
        {
            while (queue.Count > 0 && instance == null)
            {
                instance = queue.Dequeue();
            }
        }

        if (instance == null)
        {
            instance = Object.Instantiate(prefab);
            PooledObject pooledObject = instance.GetComponent<PooledObject>();

            if (pooledObject == null)
            {
                pooledObject = instance.AddComponent<PooledObject>();
            }

            pooledObject.SetPrefabKey(prefab);
        }

        instance.transform.SetParent(parent);
        instance.transform.SetPositionAndRotation(position, rotation);
        instance.SetActive(true);
        return instance;
    }

    public static void Release(GameObject instance)
    {
        if (instance == null)
        {
            return;
        }

        PooledObject pooledObject = instance.GetComponent<PooledObject>();

        if (pooledObject == null || pooledObject.PrefabKey == null)
        {
            Object.Destroy(instance);
            return;
        }

        instance.SetActive(false);
        instance.transform.SetParent(null);

        Queue<GameObject> queue;

        if (!pooledObjects.TryGetValue(pooledObject.PrefabKey, out queue))
        {
            queue = new Queue<GameObject>();
            pooledObjects.Add(pooledObject.PrefabKey, queue);
        }

        queue.Enqueue(instance);
    }
}
