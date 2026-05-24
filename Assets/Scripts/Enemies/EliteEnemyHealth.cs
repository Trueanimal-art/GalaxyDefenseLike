using TMPro;
using UnityEngine;

public class EliteEnemyHealth : EnemyHealth
{
    [Header("Segments")]
    [SerializeField] private int segmentCount = 10;
    [SerializeField] private int healthPerSegment = 15;

    [Header("World Visuals")]
    [SerializeField] private Vector3 segmentTextOffset = new Vector3(0f, 0.95f, 0f);
    [SerializeField] private Vector3 healthBarOffset = new Vector3(0f, 0.65f, 0f);
    [SerializeField] private Vector2 healthBarSize = new Vector2(0.9f, 0.12f);
    [SerializeField] private Color textColor = Color.white;
    [SerializeField] private Color barBackgroundColor = new Color(0f, 0f, 0f, 0.8f);
    [SerializeField] private Color barFillColor = new Color(0.8f, 0.2f, 1f);

    private static Sprite barSprite;

    private int currentSegments;
    private TextMeshPro segmentText;
    private Transform healthBarRoot;
    private SpriteRenderer healthBarBackground;
    private SpriteRenderer healthBarFill;

    protected override void Start()
    {
        maxHealth = Mathf.Max(1, healthPerSegment);
        currentSegments = Mathf.Max(1, segmentCount);
        currentHealth = maxHealth;

        EnsureVisuals();
        UpdateSegmentVisuals();
    }

    public override void TakeDamage(int damage)
    {
        if (damage <= 0)
        {
            return;
        }

        int remainingDamage = damage;

        while (remainingDamage > 0 && currentSegments > 0)
        {
            if (remainingDamage < currentHealth)
            {
                currentHealth -= remainingDamage;
                remainingDamage = 0;
            }
            else
            {
                remainingDamage -= currentHealth;
                currentSegments--;

                if (currentSegments <= 0)
                {
                    currentHealth = 0;
                    UpdateSegmentVisuals();
                    Die();
                    return;
                }

                currentHealth = maxHealth;
            }
        }

        UpdateSegmentVisuals();
    }

    private void EnsureVisuals()
    {
        EnsureSegmentText();
        EnsureHealthBar();
    }

    private void EnsureSegmentText()
    {
        Transform textTransform = transform.Find("EliteSegmentText");

        if (textTransform == null)
        {
            GameObject textObject = new GameObject("EliteSegmentText");
            textTransform = textObject.transform;
            textTransform.SetParent(transform);
        }

        textTransform.localPosition = segmentTextOffset;
        textTransform.localRotation = Quaternion.identity;
        textTransform.localScale = Vector3.one * 0.18f;

        segmentText = textTransform.GetComponent<TextMeshPro>();

        if (segmentText == null)
        {
            segmentText = textTransform.gameObject.AddComponent<TextMeshPro>();
        }

        segmentText.alignment = TextAlignmentOptions.Center;
        segmentText.fontSize = 3.5f;
        segmentText.color = textColor;

        MeshRenderer textRenderer = segmentText.GetComponent<MeshRenderer>();

        if (textRenderer != null)
        {
            textRenderer.sortingOrder = 20;
        }
    }

    private void EnsureHealthBar()
    {
        Transform barTransform = transform.Find("EliteSegmentHealthBar");

        if (barTransform == null)
        {
            GameObject barObject = new GameObject("EliteSegmentHealthBar");
            barTransform = barObject.transform;
            barTransform.SetParent(transform);
        }

        healthBarRoot = barTransform;
        healthBarRoot.localPosition = healthBarOffset;
        healthBarRoot.localRotation = Quaternion.identity;
        healthBarRoot.localScale = Vector3.one;

        healthBarBackground = EnsureBarPart("Background", barBackgroundColor, 18);
        healthBarFill = EnsureBarPart("Fill", barFillColor, 19);

        healthBarBackground.transform.localPosition = Vector3.zero;
        healthBarBackground.transform.localScale = new Vector3(healthBarSize.x, healthBarSize.y, 1f);
    }

    private SpriteRenderer EnsureBarPart(string partName, Color color, int sortingOrder)
    {
        Transform partTransform = healthBarRoot.Find(partName);

        if (partTransform == null)
        {
            GameObject partObject = new GameObject(partName);
            partTransform = partObject.transform;
            partTransform.SetParent(healthBarRoot);
        }

        SpriteRenderer spriteRenderer = partTransform.GetComponent<SpriteRenderer>();

        if (spriteRenderer == null)
        {
            spriteRenderer = partTransform.gameObject.AddComponent<SpriteRenderer>();
        }

        spriteRenderer.sprite = GetBarSprite();
        spriteRenderer.color = color;
        spriteRenderer.sortingOrder = sortingOrder;

        return spriteRenderer;
    }

    private void UpdateSegmentVisuals()
    {
        if (segmentText != null)
        {
            segmentText.text = currentSegments.ToString();
        }

        if (healthBarFill == null)
        {
            return;
        }

        float healthRatio = maxHealth > 0 ? Mathf.Clamp01((float)currentHealth / maxHealth) : 0f;
        healthBarFill.transform.localScale = new Vector3(healthBarSize.x * healthRatio, healthBarSize.y, 1f);
        healthBarFill.transform.localPosition = new Vector3(-healthBarSize.x * (1f - healthRatio) * 0.5f, 0f, 0f);
    }

    private static Sprite GetBarSprite()
    {
        if (barSprite != null)
        {
            return barSprite;
        }

        Texture2D texture = new Texture2D(1, 1);
        texture.SetPixel(0, 0, Color.white);
        texture.Apply();
        texture.filterMode = FilterMode.Point;

        barSprite = Sprite.Create(texture, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);
        return barSprite;
    }
}
