using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] protected int maxHealth = 10;
    [SerializeField] protected int xpReward = 5;

    protected int currentHealth;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;

    protected virtual void Start()
    {
        SetCurrentHealth(maxHealth);
    }

    public virtual void TakeDamage(int damage)
    {
        if (damage <= 0)
        {
            return;
        }

        currentHealth -= damage;
        OnHealthChanged();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    protected virtual void Die()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddXp(xpReward);
        }

        Destroy(gameObject);
    }

    protected void SetCurrentHealth(int value)
    {
        currentHealth = Mathf.Clamp(value, 0, maxHealth);
        OnHealthChanged();
    }

    protected virtual void OnHealthChanged()
    {
    }
}
