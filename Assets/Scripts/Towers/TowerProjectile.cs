using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class TowerProjectile : MonoBehaviour
{
    [SerializeField] private float lifeTime = 4f;
    [SerializeField] private float hitDistance = 0.12f;

    private Transform target;
    private Vector3 lastTargetPosition;
    private float moveSpeed;
    private float splashRadius;
    private float age;
    private int damage;
    private TowerProjectileImpactMode impactMode;
    private Rigidbody2D rb;

    public void Configure(Transform newTarget, int newDamage, float newMoveSpeed, float newSplashRadius, TowerProjectileImpactMode newImpactMode)
    {
        target = newTarget;
        damage = Mathf.Max(0, newDamage);
        moveSpeed = Mathf.Max(0.1f, newMoveSpeed);
        splashRadius = Mathf.Max(0f, newSplashRadius);
        impactMode = newImpactMode;
        age = 0f;

        if (target != null)
        {
            lastTargetPosition = target.position;
        }
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
    }

    private void OnEnable()
    {
        age = 0f;
    }

    private void FixedUpdate()
    {
        age += Time.fixedDeltaTime;

        if (age >= lifeTime)
        {
            Release();
            return;
        }

        if (target != null)
        {
            lastTargetPosition = target.position;
        }

        Vector2 direction = ((Vector2)lastTargetPosition - rb.position);

        if (direction.sqrMagnitude <= hitDistance * hitDistance)
        {
            Impact(null);
            return;
        }

        Vector2 newPosition = rb.position + direction.normalized * moveSpeed * Time.fixedDeltaTime;
        rb.MovePosition(newPosition);

        if (transform.position.y > 10f || transform.position.y < -10f || transform.position.x < -10f || transform.position.x > 10f)
        {
            Release();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Enemy"))
        {
            return;
        }

        Impact(other.GetComponent<EnemyHealth>());
    }

    private void Impact(EnemyHealth hitEnemy)
    {
        if (impactMode == TowerProjectileImpactMode.Area && splashRadius > 0f)
        {
            DamageArea();
        }
        else
        {
            DamageDirectTarget(hitEnemy);
        }

        Release();
    }

    private void DamageDirectTarget(EnemyHealth hitEnemy)
    {
        EnemyHealth enemyHealth = hitEnemy;

        if (enemyHealth == null && target != null)
        {
            enemyHealth = target.GetComponent<EnemyHealth>();
        }

        if (enemyHealth == null)
        {
            Collider2D hit = Physics2D.OverlapCircle(transform.position, hitDistance);

            if (hit != null && hit.CompareTag("Enemy"))
            {
                enemyHealth = hit.GetComponent<EnemyHealth>();
            }
        }

        if (enemyHealth != null)
        {
            enemyHealth.TakeDamage(damage);
        }
    }

    private void DamageArea()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, splashRadius);

        foreach (Collider2D hit in hits)
        {
            if (hit == null || !hit.CompareTag("Enemy"))
            {
                continue;
            }

            EnemyHealth enemyHealth = hit.GetComponent<EnemyHealth>();

            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(damage);
            }
        }
    }

    private void Release()
    {
        target = null;
        TowerObjectPool.Release(gameObject);
    }
}
