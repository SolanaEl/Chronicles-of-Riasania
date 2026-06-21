using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class EnemyHealthBar : MonoBehaviour
{
    [SerializeField] private Image fillImage;
    [SerializeField] private TextMeshProUGUI percentageText;
    private float maxHealth = 100f;

    public void SetMaxHealth(float health)
    {
        maxHealth = health;
        UpdateHealth(health);
    }

    public void UpdateHealth(float currentHealth)
    {
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);

        if (fillImage != null)
            fillImage.fillAmount = maxHealth > 0f ? currentHealth / maxHealth : 0f;

        if (percentageText != null)
            percentageText.text = Mathf.RoundToInt(currentHealth).ToString();
    }

    public void Show()
    {
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
