using System.Collections.Generic;
using System.Linq;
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
    [SerializeField] private int cardsPerLevelUp = 3;

    [Header("References")]
    [SerializeField] private PlayerController playerController;
    [SerializeField] private BaseCoreHealth baseCoreHealth;
    [SerializeField] private CardManager cardManager;
    [SerializeField] private TowerManager towerManager;

    [Header("Upgrade Values")]
    [SerializeField] private int damageUpgradeAmount = 5;
    [SerializeField] private float fireRateUpgradeAmount = 0.1f;
    [SerializeField] private int baseHealthUpgradeAmount = 20;

    private readonly List<Button> cardButtons = new List<Button>();
    private readonly List<CardDefinition> currentCardOptions = new List<CardDefinition>();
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

        EnsureReferences();
        SetupCardButtons();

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

        PrepareCardOptions();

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
        ApplyCard(new CardDefinition("legacy_damage", "Damage Upgrade", $"+{damageUpgradeAmount} player damage", UpgradeCardType.PlayerDamage, CardRarity.Common, 1, intAmount: damageUpgradeAmount));
    }

    public void SelectFireRateUpgrade()
    {
        ApplyCard(new CardDefinition("legacy_fire_rate", "Fire Rate Upgrade", $"-{fireRateUpgradeAmount:0.##}s player fire delay", UpgradeCardType.PlayerFireRate, CardRarity.Common, 1, floatAmount: fireRateUpgradeAmount));
    }

    public void SelectBaseHealthUpgrade()
    {
        ApplyCard(new CardDefinition("legacy_base_hp", "Base Health Upgrade", $"+{baseHealthUpgradeAmount} max base HP", UpgradeCardType.BaseMaxHealth, CardRarity.Common, 1, intAmount: baseHealthUpgradeAmount));
    }

    public void SelectCard(int cardIndex)
    {
        if (cardIndex < 0 || cardIndex >= currentCardOptions.Count)
            return;

        ApplyCard(currentCardOptions[cardIndex]);
    }

    private void ApplyCard(CardDefinition card)
    {
        if (card == null)
            return;

        switch (card.Type)
        {
            case UpgradeCardType.PlayerDamage:
                if (playerController != null)
                {
                    playerController.IncreaseDamage(card.IntAmount);
                }
                break;

            case UpgradeCardType.PlayerFireRate:
                if (playerController != null)
                {
                    playerController.ReduceFireInterval(card.FloatAmount);
                }
                break;

            case UpgradeCardType.PlayerRange:
                if (playerController != null)
                {
                    playerController.IncreaseAttackRange(card.FloatAmount);
                }
                break;

            case UpgradeCardType.BaseMaxHealth:
                if (baseCoreHealth != null)
                {
                    baseCoreHealth.IncreaseMaxHealth(card.IntAmount);
                }
                break;

            case UpgradeCardType.BaseHeal:
                if (baseCoreHealth != null)
                {
                    baseCoreHealth.Heal(card.IntAmount);
                }
                break;

            case UpgradeCardType.BuildTower:
                if (towerManager != null)
                {
                    towerManager.TryBuildNextTower(card.TowerDefinition);
                }
                break;

            case UpgradeCardType.TowerDamage:
                if (towerManager != null)
                {
                    towerManager.IncreaseAllTowerDamage(card.IntAmount);
                }
                break;

            case UpgradeCardType.TowerFireRate:
                if (towerManager != null)
                {
                    towerManager.ReduceAllTowerFireIntervals(card.FloatAmount);
                }
                break;

            case UpgradeCardType.TowerRange:
                if (towerManager != null)
                {
                    towerManager.IncreaseAllTowerRanges(card.FloatAmount);
                }
                break;
        }

        HideLevelUpPanel();
    }

    private void EnsureReferences()
    {
        if (playerController == null)
        {
            playerController = FindObjectOfType<PlayerController>();
        }

        if (baseCoreHealth == null)
        {
            baseCoreHealth = FindObjectOfType<BaseCoreHealth>();
        }

        if (cardManager == null)
        {
            cardManager = FindObjectOfType<CardManager>();
        }

        if (cardManager == null)
        {
            cardManager = gameObject.AddComponent<CardManager>();
        }

        cardManager.Initialize();

        if (towerManager == null)
        {
            towerManager = FindObjectOfType<TowerManager>();
        }

        if (towerManager == null)
        {
            GameObject towerManagerObject = new GameObject("TowerManager");
            towerManager = towerManagerObject.AddComponent<TowerManager>();
        }

        if (playerController != null)
        {
            towerManager.Configure(playerController.ProjectilePrefab, playerController.ProjectilesContainer);
        }

        towerManager.Initialize();
    }

    private void SetupCardButtons()
    {
        cardButtons.Clear();

        if (levelUpPanel == null)
            return;

        Button[] buttons = levelUpPanel.GetComponentsInChildren<Button>(true)
            .OrderBy(button => button.name)
            .ToArray();

        for (int i = 0; i < buttons.Length; i++)
        {
            Button button = buttons[i];
            int cardIndex = i;
            button.onClick = new Button.ButtonClickedEvent();
            button.onClick.AddListener(() => SelectCard(cardIndex));
            cardButtons.Add(button);
        }
    }

    private void PrepareCardOptions()
    {
        currentCardOptions.Clear();

        if (cardManager == null)
        {
            EnsureReferences();
        }

        int optionCount = cardButtons.Count > 0 ? Mathf.Min(cardsPerLevelUp, cardButtons.Count) : cardsPerLevelUp;
        currentCardOptions.AddRange(cardManager.DrawOptions(optionCount, IsCardAvailable));

        if (currentCardOptions.Count == 0)
        {
            currentCardOptions.Add(new CardDefinition("fallback_damage", "Damage Upgrade", $"+{damageUpgradeAmount} player damage", UpgradeCardType.PlayerDamage, CardRarity.Common, 1, intAmount: damageUpgradeAmount));
        }

        UpdateCardButtons();
    }

    private bool IsCardAvailable(CardDefinition card)
    {
        switch (card.Type)
        {
            case UpgradeCardType.BuildTower:
                return towerManager != null && towerManager.HasFreeSlot;

            case UpgradeCardType.TowerDamage:
            case UpgradeCardType.TowerFireRate:
            case UpgradeCardType.TowerRange:
                return towerManager != null && towerManager.HasBuiltTower;

            case UpgradeCardType.BaseHeal:
                return baseCoreHealth != null && baseCoreHealth.CurrentHealth < baseCoreHealth.MaxHealth;

            default:
                return true;
        }
    }

    private void UpdateCardButtons()
    {
        for (int i = 0; i < cardButtons.Count; i++)
        {
            Button button = cardButtons[i];
            bool hasCard = i < currentCardOptions.Count;
            button.gameObject.SetActive(hasCard);

            if (!hasCard)
                continue;

            TextMeshProUGUI label = button.GetComponentInChildren<TextMeshProUGUI>(true);

            if (label != null)
            {
                label.text = currentCardOptions[i].GetButtonText();
            }
        }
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
