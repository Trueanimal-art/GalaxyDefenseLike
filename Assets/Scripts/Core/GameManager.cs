using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Level System")]
    [SerializeField] private int currentLevel = 1;
    [SerializeField] private int currentXp = 0;
    [SerializeField] private int xpToNextLevel = 20;
    [SerializeField] private int xpStep = 10;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private TextMeshProUGUI xpText;
    [SerializeField] private Slider xpSlider;

    [Header("Level Up UI")]
    [SerializeField] private GameObject levelUpPanel;

    [Header("References")]
    [SerializeField] private PlayerController playerController;
    [SerializeField] private BaseCoreHealth baseCoreHealth;

    [Header("Upgrade Values")]
    [SerializeField] private int damageUpgradeAmount = 5;
    [SerializeField] private float fireRateUpgradeAmount = 0.1f;
    [SerializeField] private int baseHealthUpgradeAmount = 20;

    private bool isGameOver = false;

    public int CurrentLevel => currentLevel;
    public int CurrentXp => currentXp;
    public int XpToNextLevel => xpToNextLevel;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    private void Start()
    {
        Time.timeScale = 1f;

        UpdateLevelUI();
        UpdateXpUI();

        if (levelUpPanel != null)
        {
            levelUpPanel.SetActive(false);
        }
    }

    public void AddXp(int amount)
    {
        if (isGameOver)
            return;

        currentXp += amount;

        while (currentXp >= xpToNextLevel)
        {
            currentXp -= xpToNextLevel;
            LevelUp();
        }

        UpdateXpUI();
    }

    private void LevelUp()
    {
        currentLevel++;
        xpToNextLevel += xpStep;

        Debug.Log($"Level Up! Current Level: {currentLevel}");

        UpdateLevelUI();
        ShowLevelUpPanel();
    }

    private void UpdateLevelUI()
    {
        if (levelText != null)
        {
            levelText.text = $"Level: {currentLevel}";
        }
    }

    private void UpdateXpUI()
    {
        if (xpText != null)
        {
            xpText.text = $"XP: {currentXp}/{xpToNextLevel}";
        }

        if (xpSlider != null)
        {
            xpSlider.maxValue = xpToNextLevel;
            xpSlider.value = currentXp;
        }
    }

    private void ShowLevelUpPanel()
    {
        if (isGameOver)
            return;

        if (levelUpPanel != null)
        {
            levelUpPanel.SetActive(true);
            Time.timeScale = 0f;
        }
    }

    private void HideLevelUpPanel()
    {
        if (isGameOver)
            return;

        if (levelUpPanel != null)
        {
            levelUpPanel.SetActive(false);
            Time.timeScale = 1f;
        }
    }

    public void SelectDamageUpgrade()
    {
        if (playerController != null)
        {
            playerController.IncreaseDamage(damageUpgradeAmount);
        }

        HideLevelUpPanel();
    }

    public void SelectFireRateUpgrade()
    {
        if (playerController != null)
        {
            playerController.ReduceFireInterval(fireRateUpgradeAmount);
        }

        HideLevelUpPanel();
    }

    public void SelectBaseHealthUpgrade()
    {
        if (baseCoreHealth != null)
        {
            baseCoreHealth.IncreaseMaxHealth(baseHealthUpgradeAmount);
        }

        HideLevelUpPanel();
    }

    public void GameOver()
    {
        if (isGameOver)
            return;

        isGameOver = true;

        if (levelUpPanel != null)
        {
            levelUpPanel.SetActive(false);
        }

        Time.timeScale = 0f;
        Debug.Log("GAME OVER");
    }
}