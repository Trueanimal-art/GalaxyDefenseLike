using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyMover : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private int damageToBase = 5;

    private Vector2 moveDirection = Vector2.down;
    private Rigidbody2D rb;
    private bool movementEnabled = true;

    public float MoveSpeed => moveSpeed;
    public int DamageToBase => damageToBase;
    public bool MovementEnabled => movementEnabled;

    public void SetMoveDirection(Vector2 direction)
    {
        if (direction.sqrMagnitude > 0.0001f)
        {
            moveDirection = direction.normalized;
        }
    }

    public void SetMovementEnabled(bool isEnabled)
    {
        movementEnabled = isEnabled;
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
    }

    private void FixedUpdate()
    {
        if (movementEnabled)
        {
            Vector2 newPosition = rb.position + moveDirection * moveSpeed * Time.fixedDeltaTime;
            rb.MovePosition(newPosition);
        }

        if (transform.position.y < -10f)
        {
            Debug.Log("Enemy destroyed: went below screen");
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Enemy triggered with: " + other.name);

        if (other.CompareTag("BaseCore"))
        {
            Debug.Log("Enemy hit BaseCore");

            BaseCoreHealth baseCoreHealth = other.GetComponent<BaseCoreHealth>();

            if (baseCoreHealth != null)
            {
                baseCoreHealth.TakeDamage(damageToBase);
            }
            else
            {
                Debug.LogError("BaseCoreHealth component not found on BaseCore");
            }

            Destroy(gameObject);
        }
    }
}
