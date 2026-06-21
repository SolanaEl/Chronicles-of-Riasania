using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public static partial class GameplayUISetup
{
    static TMP_Text FindOrCreateHudText(Transform parent, string name, string defaultText, Vector2 anchoredPosition)
    {
        Transform pointPanel = parent.Find("PointPanel");
        Transform textParent = pointPanel != null ? pointPanel : parent;

        Transform existing = textParent.Find(name);
        if (existing == null)
            existing = parent.Find(name);

        if (existing == null)
        {
            GameObject old = GameObject.Find(name);
            if (old != null)
                existing = old.transform;
        }

        GameObject textObj;
        if (existing != null)
        {
            textObj = existing.gameObject;
            if (textObj.transform.parent != textParent)
                textObj.transform.SetParent(textParent, false);
        }
        else
        {
            textObj = new GameObject(name, typeof(RectTransform));
            textObj.transform.SetParent(textParent, false);
            textObj.layer = textParent.gameObject.layer;
            textObj.AddComponent<TextMeshProUGUI>();
        }

        RectTransform rect = textObj.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(1f, 1f);
        rect.anchorMax = new Vector2(1f, 1f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(70f, 44f);
        rect.anchoredPosition = anchoredPosition;
        rect.localScale = Vector3.one;

        TMP_Text tmp = textObj.GetComponent<TMP_Text>();
        ConfigureCounterText(tmp, defaultText);

        return tmp;
    }

    static void SetupCounterTexts(Transform hudRoot)
    {
        Transform pointPanel = hudRoot.Find("PointPanel");
        if (pointPanel == null)
            return;

        ConfigureCounterTextLayout(pointPanel, "WaveCounterText", "1", new Vector2(-45f, -30f));
        ConfigureCounterTextLayout(pointPanel, "KillCounterText", "0", new Vector2(-45f, -105f));
        ConfigureCounterTextLayout(pointPanel, "PranikCounterText", "0", new Vector2(-45f, -175f));
    }

    static void ConfigureCounterTextLayout(Transform parent, string name, string defaultText, Vector2 anchoredPosition)
    {
        Transform existing = parent.Find(name);
        if (existing == null)
        {
            GameObject old = GameObject.Find(name);
            if (old == null)
                return;

            existing = old.transform;
            existing.SetParent(parent, false);
        }
        else if (existing.parent != parent)
        {
            existing.SetParent(parent, false);
        }

        RectTransform rect = existing.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(1f, 1f);
        rect.anchorMax = new Vector2(1f, 1f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(70f, 44f);
        rect.anchoredPosition = anchoredPosition;
        rect.localScale = Vector3.one;

        TMP_Text tmp = existing.GetComponent<TMP_Text>();
        if (tmp != null)
            ConfigureCounterText(tmp, defaultText);
    }

    static void ConfigureCounterText(TMP_Text tmp, string defaultText)
    {
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.fontSize = 40f;
        tmp.color = Color.white;
        tmp.text = defaultText;
        tmp.enableWordWrapping = false;
        tmp.overflowMode = TextOverflowModes.Overflow;
    }

    static void StretchFullScreen(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        rect.pivot = new Vector2(0.5f, 0.5f);
    }

    static void SetupSkillPanel(Transform canvasRoot)
    {
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(SkillPanelSpritePath);
        if (sprite == null)
            return;

        Image panel = FindOrCreatePanelImage(canvasRoot, "SkillPanel", sprite);
        RectTransform rect = panel.rectTransform;
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(-542f, -402f);
        rect.sizeDelta = new Vector2(580f, 180f);
        panel.raycastTarget = false;

        Transform dashSkill = canvasRoot.Find("DashSkill");
        if (dashSkill != null)
            panel.transform.SetSiblingIndex(dashSkill.GetSiblingIndex());
    }

    static void SetupPointPanel(Transform hudRoot)
    {
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(PointPanelSpritePath);
        if (sprite == null)
            return;

        Image panel = FindOrCreatePanelImage(hudRoot, "PointPanel", sprite);
        RectTransform rect = panel.rectTransform;
        rect.anchorMin = new Vector2(1f, 1f);
        rect.anchorMax = new Vector2(1f, 1f);
        rect.pivot = new Vector2(1f, 1f);
        rect.anchoredPosition = new Vector2(-1499f, -275f);
        rect.sizeDelta = new Vector2(520f, 240f);
        panel.raycastTarget = false;
        panel.transform.SetAsFirstSibling();
    }

    static Image FindOrCreatePanelImage(Transform parent, string name, Sprite sprite)
    {
        Transform existing = parent.Find(name);
        GameObject panelObj;

        if (existing != null)
        {
            panelObj = existing.gameObject;
        }
        else
        {
            panelObj = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            panelObj.transform.SetParent(parent, false);
            panelObj.layer = parent.gameObject.layer;
        }

        Image image = panelObj.GetComponent<Image>();
        image.sprite = sprite;
        image.preserveAspect = false;
        image.color = Color.white;
        return image;
    }
}
