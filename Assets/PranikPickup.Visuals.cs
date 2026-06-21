using TMPro;
using UnityEngine;

public partial class PranikPickup
{
    void BuildVisualsFromSprite(Sprite sprite)
    {
        if (sprite == null)
            return;

        GameObject visual = new GameObject("Visual");
        visual.transform.SetParent(transform, false);
        visual.transform.localPosition = Vector3.zero;
        visualRoot = visual.transform;

        spriteRenderer = visual.AddComponent<SpriteRenderer>();
        spriteRenderer.sprite = sprite;
        spriteRenderer.sortingOrder = 50;

        GameObject promptObj = new GameObject("PromptE");
        promptObj.transform.SetParent(visual.transform, false);

        promptText = promptObj.AddComponent<TextMeshPro>();
        if (TMP_Settings.defaultFontAsset != null)
            promptText.font = TMP_Settings.defaultFontAsset;

        promptText.text = "E";
        promptText.fontStyle = FontStyles.Bold;
        promptText.alignment = TextAlignmentOptions.Center;
        promptText.color = new Color(1f, 0.95f, 0.2f);
        promptText.enableWordWrapping = false;
        promptText.gameObject.SetActive(false);
    }

    public void ApplyVisualSettings()
    {
        CacheReferences();

        if (visualRoot != null)
            visualRoot.localScale = Vector3.one * visualScale;

        if (spriteRenderer != null && spriteRenderer.sprite != null)
            spriteWorldHeight = spriteRenderer.sprite.bounds.size.y * visualScale;

        if (promptText != null && spriteRenderer != null && spriteRenderer.sprite != null)
        {
            float height = spriteRenderer.sprite.bounds.size.y;
            promptText.transform.localPosition = new Vector3(0f, height * promptHeightFactor, -0.05f);
            promptText.transform.localScale = Vector3.one;
            promptText.fontSize = promptFontSize;
            promptText.text = "E";

            MeshRenderer textRenderer = promptText.GetComponent<MeshRenderer>();
            if (textRenderer != null)
                textRenderer.sortingOrder = 60;
        }

        if (triggerCollider != null)
            triggerCollider.center = Vector3.up * Mathf.Max(spriteWorldHeight * 0.5f, 0.5f);
    }

    void EnsurePhysics()
    {
        pickupRigidbody = GetComponent<Rigidbody>();
        if (pickupRigidbody == null)
        {
            pickupRigidbody = gameObject.AddComponent<Rigidbody>();
            pickupRigidbody.isKinematic = true;
            pickupRigidbody.useGravity = false;
        }

        triggerCollider = GetComponent<SphereCollider>();
        if (triggerCollider == null)
        {
            triggerCollider = gameObject.AddComponent<SphereCollider>();
            triggerCollider.isTrigger = true;
        }

        triggerCollider.radius = pickupRadius;
        triggerCollider.center = Vector3.up * Mathf.Max(spriteWorldHeight * 0.5f, 0.5f);
    }

#if UNITY_EDITOR
    void OnValidate()
    {
        CacheReferences();
        ApplyVisualSettings();
    }
#endif
}
