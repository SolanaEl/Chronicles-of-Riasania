using UnityEngine;
using UnityEngine.UI;
using TMPro;
#if UNITY_EDITOR
using UnityEditor;
#endif

[RequireComponent(typeof(PlayerController))]
public class HealSkill : MonoBehaviour
{
    [SerializeField] private Image iconImage;
    [SerializeField] private TextMeshProUGUI cooldownText;
    [SerializeField] private float healPercent = 0.5f;
    [SerializeField] private float healCooldown = 8f;
    [SerializeField] private KeyCode healKey = KeyCode.H;

    private PlayerController player;
    private float cooldownTimer;

    void Start()
    {
        player = GetComponent<PlayerController>();
        EnsureHudIcon();
        UpdateUI();
    }

    void Update()
    {
        if (cooldownTimer > 0f)
            cooldownTimer -= Time.deltaTime;

        if (Input.GetKeyDown(healKey))
            TryHeal();

        UpdateUI();
    }

    void TryHeal()
    {
        if (cooldownTimer > 0f)
            return;

        PranikManager pranik = PranikManager.Instance;
        if (pranik == null || !pranik.TrySpendForHeal())
            return;

        float healAmount = player.MaxHealth * healPercent;
        player.Heal(healAmount);
        cooldownTimer = healCooldown;
    }

    void UpdateUI()
    {
        PranikManager pranik = PranikManager.Instance;
        bool hasEnough = pranik != null && pranik.PranikCount >= pranik.PraniksForHeal;
        bool ready = cooldownTimer <= 0f && hasEnough;

        if (iconImage != null)
            iconImage.color = ready ? Color.white : Color.gray;

        if (cooldownText != null)
        {
            if (cooldownTimer > 0f)
                cooldownText.text = Mathf.Ceil(cooldownTimer).ToString();
            else if (!hasEnough)
                cooldownText.text = $"{pranik?.PranikCount ?? 0}/{pranik?.PraniksForHeal ?? 3}";
            else
                cooldownText.text = "";
        }
    }

    void EnsureHudIcon()
    {
        if (iconImage != null)
            return;

        GameObject dash = GameObject.Find("DashSkill");
        if (dash == null)
            return;

        RectTransform dashRect = dash.GetComponent<RectTransform>();
        Transform parent = dashRect.parent;

        GameObject healObj = new GameObject("HealSkill", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        healObj.transform.SetParent(parent, false);
        healObj.layer = dash.layer;

        RectTransform healRect = healObj.GetComponent<RectTransform>();
        healRect.anchorMin = dashRect.anchorMin;
        healRect.anchorMax = dashRect.anchorMax;
        healRect.pivot = dashRect.pivot;
        healRect.sizeDelta = dashRect.sizeDelta;
        healRect.anchoredPosition = new Vector2(dashRect.anchoredPosition.x, 0f);
        healRect.localScale = dashRect.localScale;

        Image image = healObj.GetComponent<Image>();
        image.sprite = LoadHillSprite();
        image.preserveAspect = false;
        image.color = Color.white;

        iconImage = image;

        GameObject cooldownObj = new GameObject("HealCooldownText", typeof(RectTransform));
        cooldownObj.transform.SetParent(healObj.transform, false);
        RectTransform cdRect = cooldownObj.GetComponent<RectTransform>();
        cdRect.anchorMin = Vector2.zero;
        cdRect.anchorMax = Vector2.one;
        cdRect.offsetMin = Vector2.zero;
        cdRect.offsetMax = Vector2.zero;

        cooldownText = cooldownObj.AddComponent<TextMeshProUGUI>();
        cooldownText.alignment = TextAlignmentOptions.Center;
        cooldownText.fontSize = 28f;
        cooldownText.color = Color.white;
    }

    static Sprite LoadHillSprite()
    {
#if UNITY_EDITOR
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/MenuUI/hill.png");
        if (sprite != null)
            return sprite;
#endif
        return Resources.Load<Sprite>("MenuUI/hill");
    }
}
