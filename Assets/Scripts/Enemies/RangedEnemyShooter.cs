using UnityEngine;

[RequireComponent(typeof(EnemyMover))]
public class RangedEnemyShooter : MonoBehaviour
{
    [Header("Stop And Shoot")]
    [SerializeField] private float stopAtY = -2.5f;
    [SerializeField] private float minTravelBeforeStop = 0.5f;
    [SerializeField] private float fireInterval = 1.5f;
    [SerializeField] private int projectileDamage = 3;

    [Header("Projectile")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private float projectileSpeed = 6f;
    [SerializeField] private Vector3 fireOffset = new Vector3(0f, -0.35f, 0f);
    [SerializeField] private Color fallbackProjectileColor = new Color(0.3f, 0.75f, 1f);

    private static Sprite fallbackProjectileSprite;

    private EnemyMover enemyMover;
    private float fireTimer;
    private float spawnY;
    private bool isStopped;
    private bool warnedAboutInvalidProjectilePrefab;

    private void Awake()
    {
        enemyMover = GetComponent<EnemyMover>();
        spawnY = transform.position.y;
    }

    private void Update()
    {
        if (!isStopped && HasReachedStopPoint())
        {
            isStopped = true;
            enemyMover.SetMovementEnabled(false);
            fireTimer = fireInterval;
        }

        if (!isStopped)
        {
            return;
        }

        fireTimer += Time.deltaTime;

        if (fireTimer >= fireInterval)
        {
            fireTimer = 0f;
            Shoot();
        }
    }

    private bool HasReachedStopPoint()
    {
        float traveledDistance = Mathf.Abs(spawnY - transform.position.y);
        return transform.position.y <= stopAtY && traveledDistance >= minTravelBeforeStop;
    }

    private void Shoot()
    {
        Vector3 firePosition = transform.position + fireOffset;
        GameObject projectileObject = CreateProjectile(firePosition);

        EnemyProjectile projectile = projectileObject.GetComponent<EnemyProjectile>();

        projectile.Configure(Vector2.down, projectileDamage, projectileSpeed);
    }

    private GameObject CreateProjectile(Vector3 position)
    {
        if (projectilePrefab != null && projectilePrefab.GetComponent<EnemyProjectile>() != null)
        {
            return Instantiate(projectilePrefab, position, Quaternion.identity);
        }

        if (projectilePrefab != null && !warnedAboutInvalidProjectilePrefab)
        {
            Debug.LogWarning($"{name}: projectile prefab must have {nameof(EnemyProjectile)}. Using fallback enemy projectile instead.");
            warnedAboutInvalidProjectilePrefab = true;
        }

        return CreateFallbackProjectile(position);
    }

    private GameObject CreateFallbackProjectile(Vector3 position)
    {
        GameObject projectileObject = new GameObject("EnemyProjectile");
        projectileObject.transform.position = position;
        projectileObject.transform.localScale = Vector3.one * 0.28f;

        SpriteRenderer spriteRenderer = projectileObject.AddComponent<SpriteRenderer>();
        spriteRenderer.sprite = GetFallbackProjectileSprite();
        spriteRenderer.color = fallbackProjectileColor;
        spriteRenderer.sortingOrder = 4;

        CircleCollider2D circleCollider = projectileObject.AddComponent<CircleCollider2D>();
        circleCollider.isTrigger = true;

        Rigidbody2D projectileRigidbody = projectileObject.AddComponent<Rigidbody2D>();
        projectileRigidbody.bodyType = RigidbodyType2D.Kinematic;
        projectileRigidbody.gravityScale = 0f;
        projectileRigidbody.freezeRotation = true;

        projectileObject.AddComponent<EnemyProjectile>();
        return projectileObject;
    }

    private static Sprite GetFallbackProjectileSprite()
    {
        if (fallbackProjectileSprite != null)
        {
            return fallbackProjectileSprite;
        }

        Texture2D texture = new Texture2D(1, 1);
        texture.SetPixel(0, 0, Color.white);
        texture.Apply();
        texture.filterMode = FilterMode.Point;

        fallbackProjectileSprite = Sprite.Create(texture, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);
        return fallbackProjectileSprite;
    }
}
