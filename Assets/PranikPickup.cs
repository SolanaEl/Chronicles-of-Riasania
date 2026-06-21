using TMPro;
using UnityEngine;

[DisallowMultipleComponent]
public partial class PranikPickup : MonoBehaviour
{
    [Header("Ссылки (иерархия префаба)")]
    [SerializeField] private Transform visualRoot;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private TextMeshPro promptText;

    [Header("Размер")]
    [SerializeField] private float visualScale = 0.7f;
    [SerializeField] private float promptHeightFactor = 1.25f;
    [SerializeField] private float promptFontSize = 22f;

    [Header("Подбор")]
    [SerializeField] private float pickupRadius = 8f;
    [SerializeField] private float floatAmplitude = 0.2f;
    [SerializeField] private float floatSpeed = 2.5f;

    private Transform player;
    private Rigidbody pickupRigidbody;
    private SphereCollider triggerCollider;
    private float spriteWorldHeight;
    private Vector3 basePosition;
    private bool collected;

    public bool IsCollected => collected;

    public void Initialize(Transform playerTransform, Vector3 worldPosition, float scale, Sprite sprite)
    {
        player = playerTransform ?? FindPlayer();
        basePosition = worldPosition;
        visualScale = scale;
        transform.position = worldPosition;

        CacheReferences();

        if (visualRoot == null || spriteRenderer == null)
            BuildVisualsFromSprite(sprite);

        ApplyVisualSettings();
        EnsurePhysics();
    }

    void CacheReferences()
    {
        if (visualRoot == null)
        {
            Transform visual = transform.Find("Visual");
            if (visual != null)
                visualRoot = visual;
        }

        if (spriteRenderer == null && visualRoot != null)
            spriteRenderer = visualRoot.GetComponent<SpriteRenderer>();

        if (promptText == null && visualRoot != null)
        {
            Transform prompt = visualRoot.Find("PromptE");
            if (prompt != null)
                promptText = prompt.GetComponent<TextMeshPro>();
        }
    }
}
