using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyProjectile : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float lifeTime = 4f;
    [SerializeField] private int damageToBase = 3;

    private Vector2 moveDirection = Vector2.down;
    private Rigidbody2D rb;

    public void Configure(Vector2 direction, int damage, float speed)
    {
        if (direction.sqrMagnitude > 0.0001f)
        {
            moveDirection = direction.normalized;
        }

        damageToBase = Mathf.Max(0, damage);
        moveSpeed = Mathf.Max(0.1f, speed);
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
        if (!other.CompareTag("BaseCore"))
        {
            return;
        }

        BaseCoreHealth baseCoreHealth = other.GetComponent<BaseCoreHealth>();

        if (baseCoreHealth != null)
        {
            baseCoreHealth.TakeDamage(damageToBase);
        }

        Destroy(gameObject);
    }
}
