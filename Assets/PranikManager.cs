using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class PranikManager : MonoBehaviour
{
    public static PranikManager Instance { get; private set; }

    [SerializeField] private Sprite pranikSprite;
    [SerializeField] private PranikPickup pickupPrefab;
    [SerializeField] private float pickupScale = 0.7f;
    [SerializeField] private int praniksForHeal = 3;

    private int pranikCount;
    private Transform player;

    public int PranikCount => pranikCount;

    public void SetPranikCount(int count)
    {
        pranikCount = Mathf.Max(0, count);
        UpdateHud();
    }
    public int PraniksForHeal => praniksForHeal;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;
        LoadSprites();
        player = FindPlayerTransform();
        UpdateHud();
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    void LoadSprites()
    {
        if (pranikSprite != null)
            return;

#if UNITY_EDITOR
        pranikSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/MenuUI/pranik.png");
#endif
        if (pranikSprite == null)
            pranikSprite = Resources.Load<Sprite>("MenuUI/pranik");

        if (pickupPrefab == null)
            pickupPrefab = Resources.Load<PranikPickup>("Prefabs/PranikPickup");
    }

#if UNITY_EDITOR
    void OnValidate()
    {
        if (pickupPrefab == null)
            pickupPrefab = AssetDatabase.LoadAssetAtPath<PranikPickup>("Assets/Prefabs/PranikPickup.prefab");

        if (pranikSprite == null)
            pranikSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/MenuUI/pranik.png");
    }
#endif

    static Transform FindPlayerTransform()
    {
        PlayerController controller = Object.FindObjectOfType<PlayerController>();
        if (controller != null)
            return controller.transform;

        GameObject tagged = GameObject.FindGameObjectWithTag("Player");
        if (tagged != null)
            return tagged.transform;

        GameObject named = GameObject.Find("player");
        return named != null ? named.transform : null;
    }

    public void SpawnPickup(Vector3 position)
    {
        if (player == null)
            player = FindPlayerTransform();

        if (player == null)
            return;

        LoadSprites();

        PranikPickup pickup;
        if (pickupPrefab != null)
        {
            pickup = Instantiate(pickupPrefab, position, Quaternion.identity);
        }
        else
        {
            GameObject root = new GameObject("PranikPickup");
            pickup = root.AddComponent<PranikPickup>();
        }

        pickup.Initialize(player, position, pickupScale, pranikSprite);
    }

    public void OnPranikCollected()
    {
        pranikCount++;
        UpdateHud();
    }

    public bool TrySpendForHeal()
    {
        if (pranikCount < praniksForHeal)
            return false;

        pranikCount -= praniksForHeal;
        UpdateHud();
        return true;
    }

    void UpdateHud()
    {
        if (GameHUD.Instance != null)
            GameHUD.Instance.SetPraniks(pranikCount);
    }
}
