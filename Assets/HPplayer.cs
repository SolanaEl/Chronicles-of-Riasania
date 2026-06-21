using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HPPlayer : MonoBehaviour
{
    [SerializeField] private Image fillImage;
    [SerializeField] private PlayerController player;
    [SerializeField] private TextMeshProUGUI healthText;

    void Start()
    {
        if (fillImage == null)
            fillImage = GetComponent<Image>();

        if (player == null)
            player = FindObjectOfType<PlayerController>();
    }

    void Update()
    {
        if (player == null)
            return;

        float percent = player.MaxHealth > 0f ? Mathf.Clamp01(player.CurrentHealth / player.MaxHealth) : 0f;

        if (fillImage != null)
            fillImage.fillAmount = percent;

        if (healthText != null)
            healthText.text = Mathf.RoundToInt(player.CurrentHealth).ToString();
    }
}
