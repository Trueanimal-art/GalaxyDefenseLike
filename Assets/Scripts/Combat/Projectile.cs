using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Projectile : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float lifeTime = 3f;

    private int damage = 5;
    private Vector2 moveDirection = Vector2.up;
    private Rigidbody2D rb;

    public void SetTarget(Transform target)
    {
        if (target == null)
        {
            moveDirection = Vector2.up;
            return;
        }

        moveDirection = ((Vector2)target.position - (Vector2)transform.position).normalized;
    }

    public void SetDirection(Vector2 direction)
    {
        moveDirection = direction.normalized;
    }

    public void SetDamage(int newDamage)
    {
        damage = newDamage;
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
    }

    private void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    private void FixedUpdate()
    {
        Vector2 newPosition = rb.position + moveDirection * moveSpeed * Time.fixedDeltaTime;
        rb.MovePosition(newPosition);

        if (transform.position.y > 10f || transform.position.y < -10f || transform.position.x < -10f || transform.position.x > 10f)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            EnemyHealth enemyHealth = other.GetComponent<EnemyHealth>();

            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(damage);
            }

            Destroy(gameObject);
        }

        if (other.CompareTag("BaseCore"))
        {
            Destroy(gameObject);
        }
    }
}
