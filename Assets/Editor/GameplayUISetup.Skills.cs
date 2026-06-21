using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public static partial class GameplayUISetup
{
    static void SetupHealSkillUi(Transform canvasRoot)
    {
        PlayerController player = Object.FindObjectOfType<PlayerController>();
        if (player == null)
            return;

        HealSkill heal = player.GetComponent<HealSkill>();
        if (heal == null)
            heal = player.gameObject.AddComponent<HealSkill>();

        Transform skillsRoot = canvasRoot.Find("SkillsBar");
        if (skillsRoot == null)
        {
            GameObject skillsObj = new GameObject("SkillsBar", typeof(RectTransform));
            skillsObj.transform.SetParent(canvasRoot, false);
            skillsObj.layer = canvasRoot.gameObject.layer;
            skillsRoot = skillsObj.transform;
        }

        RectTransform skillsRect = skillsRoot.GetComponent<RectTransform>();
        skillsRect.anchorMin = new Vector2(0f, 0f);
        skillsRect.anchorMax = new Vector2(0f, 0f);
        skillsRect.pivot = new Vector2(0f, 0f);
        skillsRect.anchoredPosition = new Vector2(120f, 80f);
        skillsRect.sizeDelta = new Vector2(400f, 300f);

        ReparentSkill(canvasRoot, skillsRoot, "Boom");
        ReparentSkill(canvasRoot, skillsRoot, "DashSkill");
        Image healIcon = FindOrCreateHealSkill(skillsRoot);

        Transform healCooldown = healIcon.transform.Find("HealCooldownText");
        TextMeshProUGUI cooldownText = healCooldown != null
            ? healCooldown.GetComponent<TextMeshProUGUI>()
            : null;

        SerializedObject healSo = new SerializedObject(heal);
        healSo.FindProperty("iconImage").objectReferenceValue = healIcon;
        healSo.FindProperty("cooldownText").objectReferenceValue = cooldownText;
        healSo.ApplyModifiedPropertiesWithoutUndo();
    }

    static void ReparentSkill(Transform canvasRoot, Transform skillsRoot, string name)
    {
        Transform skill = canvasRoot.Find(name);
        if (skill == null)
            skill = GameObject.Find(name)?.transform;

        if (skill != null && skill.parent != skillsRoot)
            skill.SetParent(skillsRoot, true);
    }

    static Image FindOrCreateHealSkill(Transform skillsRoot)
    {
        Transform heal = skillsRoot.Find("HealSkill");
        GameObject healObj;

        if (heal != null)
        {
            healObj = heal.gameObject;
        }
        else
        {
            healObj = new GameObject("HealSkill", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            healObj.transform.SetParent(skillsRoot, false);
            healObj.layer = skillsRoot.gameObject.layer;
        }

        RectTransform rect = healObj.GetComponent<RectTransform>();
        RectTransform dash = skillsRoot.Find("DashSkill")?.GetComponent<RectTransform>();
        if (dash != null)
        {
            rect.anchorMin = dash.anchorMin;
            rect.anchorMax = dash.anchorMax;
            rect.pivot = dash.pivot;
            rect.sizeDelta = dash.sizeDelta;
            rect.anchoredPosition = new Vector2(dash.anchoredPosition.x, 0f);
            rect.localScale = dash.localScale;
        }
        else
        {
            rect.sizeDelta = new Vector2(72f, 72f);
            rect.anchoredPosition = new Vector2(0f, 0f);
        }

        Image image = healObj.GetComponent<Image>();
        image.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/MenuUI/hill.png");
        image.preserveAspect = false;

        Transform cd = healObj.transform.Find("HealCooldownText");
        if (cd == null)
        {
            GameObject cdObj = new GameObject("HealCooldownText", typeof(RectTransform));
            cdObj.transform.SetParent(healObj.transform, false);
            RectTransform cdRect = cdObj.GetComponent<RectTransform>();
            cdRect.anchorMin = Vector2.zero;
            cdRect.anchorMax = Vector2.one;
            cdRect.offsetMin = Vector2.zero;
            cdRect.offsetMax = Vector2.zero;
            cdRect.pivot = new Vector2(0.5f, 0.5f);
            TextMeshProUGUI tmp = cdObj.AddComponent<TextMeshProUGUI>();
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.fontSize = 28f;
            tmp.color = Color.white;
        }

        return image;
    }
}
