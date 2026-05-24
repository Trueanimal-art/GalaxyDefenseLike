using UnityEngine;

public class PooledObject : MonoBehaviour
{
    public GameObject PrefabKey { get; private set; }

    public void SetPrefabKey(GameObject prefabKey)
    {
        PrefabKey = prefabKey;
    }
}
