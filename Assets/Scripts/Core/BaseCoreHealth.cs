using TMPro;
using UnityEngine;

public class BaseCoreHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private TextMeshProUGUI baseHpText;

    private int currentHealth;
    private bool isDead = false;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;

    private void Start()
    {
        currentHealth = maxHealth;
        UpdateHpText();
        Debug.Log($"BaseCore HP: {currentHealth}/{maxHealth}");
    }

    public void TakeDamage(int damage)
    {
        if (isDead)
            return;

        currentHealth -= damage;

        if (currentHealth < 0)
            currentHealth = 0;

        UpdateHpText();
        Debug.Log($"BaseCore HP: {currentHealth}/{maxHealth}");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Heal(int amount)
    {
        if (isDead)
            return;

        currentHealth += amount;

        if (currentHealth > maxHealth)
            currentHealth = maxHealth;

        UpdateHpText();
        Debug.Log($"BaseCore healed. Current HP: {currentHealth}/{maxHealth}");
    }

    public void IncreaseMaxHealth(int amount)
    {
        if (isDead)
            return;

        maxHealth += amount;
        currentHealth += amount;

        if (currentHealth > maxHealth)
            currentHealth = maxHealth;

        UpdateHpText();
        Debug.Log($"BaseCore max HP increased. Current HP: {currentHealth}/{maxHealth}");
    }

    private void UpdateHpText()
    {
        if (baseHpText != null)
        {
            baseHpText.text = $"Base HP:\n{currentHealth}/{maxHealth}";
        }
    }

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;

        Debug.Log("BaseCore destroyed. Game Over.");

        if (GameManager.Instance != null)
        {
            GameManager.Instance.GameOver();
        }
    }
}