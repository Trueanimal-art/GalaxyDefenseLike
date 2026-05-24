using UnityEngine;

public static class TowerProjectileFactory
{
    private static GameObject directProjectilePrefab;
    private static GameObject rocketProjectilePrefab;

    public static GameObject GetDirectProjectilePrefab()
    {
        if (directProjectilePrefab == null)
        {
            directProjectilePrefab = CreateProjectilePrefab("TowerDirectProjectile", new Color(0.85f, 1f, 0.95f), 0.18f);
        }

        return directProjectilePrefab;
    }

    public static GameObject GetRocketProjectilePrefab()
    {
        if (rocketProjectilePrefab == null)
        {
            rocketProjectilePrefab = CreateProjectilePrefab("TowerRocketProjectile", new Color(1f, 0.45f, 0.2f), 0.28f);
        }

        return rocketProjectilePrefab;
    }

    private static GameObject CreateProjectilePrefab(string objectName, Color color, float scale)
    {
        GameObject prefab = new GameObject(objectName);
        prefab.SetActive(false);
        prefab.transform.localScale = Vector3.one * scale;

        SpriteRenderer spriteRenderer = prefab.AddComponent<SpriteRenderer>();
        spriteRenderer.sprite = CreateSprite();
        spriteRenderer.color = color;
        spriteRenderer.sortingOrder = 5;

        CircleCollider2D collider = prefab.AddComponent<CircleCollider2D>();
        collider.isTrigger = true;

        Rigidbody2D rb = prefab.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;
        rb.freezeRotation = true;

        prefab.AddComponent<TowerProjectile>();
        prefab.AddComponent<PooledObject>().SetPrefabKey(prefab);
        Object.DontDestroyOnLoad(prefab);

        return prefab;
    }

    private static Sprite CreateSprite()
    {
        Texture2D texture = new Texture2D(1, 1);
        texture.SetPixel(0, 0, Color.white);
        texture.Apply();
        texture.filterMode = FilterMode.Point;

        return Sprite.Create(texture, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);
    }
}
