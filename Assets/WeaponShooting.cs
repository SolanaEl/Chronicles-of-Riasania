using UnityEngine;
using UnityEngine.UI;
using TMPro;

[RequireComponent(typeof(WeaponSway))]
public partial class WeaponShooting : MonoBehaviour
{
    [Header("Эффекты")]
    [SerializeField] private GunShotFlash gunShotFlash;
    [SerializeField] private GunShotFlashSprites gunShotSprites;

    [Header("Пуля")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float bulletSpeed = 50f;

    [Header("Стрельба")]
    [SerializeField] private float fireRate = 0.2f;
    [SerializeField] private Camera playerCamera;
    [SerializeField] private float reloadCooldown = 3f;
    [SerializeField] private float bulletDamage = 250f;
    [SerializeField] private float aimRange = 500f;
    [SerializeField] private LayerMask aimLayers = ~0;

    [Header("Прицел")]
    [SerializeField] private GameObject crosshair;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI cooldownText;
    [SerializeField] private Image iconImage;
    [SerializeField] private Color activeColor = Color.white;
    [SerializeField] private Color inactiveColor = Color.gray;

    private float nextFireTime;
    private float nextReloadTime;
    private float damageBonus;
    private float reloadCooldownReduction;
    private bool permanentReloadReductionApplied;
    private bool isReloading = false;
    private Animator animator;
    private Collider playerCollider;
    private WeaponSway weaponSway;

    public void SetPauseHidden(bool hidden)
    {
        gameObject.SetActive(!hidden);

        if (crosshair != null)
            crosshair.SetActive(!hidden);
    }

    void Start()
    {
        if (playerCamera == null) playerCamera = Camera.main;

        if (firePoint == null)
        {
            GameObject obj = new GameObject("FirePoint");
            obj.transform.SetParent(transform);
            obj.transform.localPosition = new Vector3(0, 0, 1f);
            firePoint = obj.transform;
        }

        animator = GetComponent<Animator>();
        weaponSway = GetComponent<WeaponSway>();
        if (crosshair != null) crosshair.SetActive(true);

        playerCollider = GetComponentInParent<Collider>();
        if (playerCollider == null) playerCollider = GetComponent<Collider>();

        if (iconImage != null)
        {
            iconImage.color = activeColor;
        }
        if (cooldownText != null)
        {
            cooldownText.text = "";
        }

        EnsureGunShotFlash();

        if (bulletPrefab != null)
        {
            Bullet prefabBullet = bulletPrefab.GetComponent<Bullet>();
            if (prefabBullet != null)
                bulletDamage = prefabBullet.Damage;
        }

        SyncReloadReductionFromPlayer();
    }

    void SyncReloadReductionFromPlayer()
    {
        ApplyReloadBonusFromPlayer();
    }

    void EnsureGunShotFlash()
    {
        if (gunShotFlash == null)
            gunShotFlash = GetComponentInChildren<GunShotFlash>(true);

        if (gunShotFlash != null)
            return;

        GameObject flashObject = new GameObject("GunShotFlash");
        flashObject.transform.SetParent(transform, false);
        flashObject.transform.localPosition = new Vector3(-2.05f, 0.92f, 0.08f);
        flashObject.transform.localRotation = Quaternion.identity;
        flashObject.transform.localScale = Vector3.one * 0.38f;
        gunShotFlash = flashObject.AddComponent<GunShotFlash>();
        gunShotFlash.AssignSpriteSet(ResolveGunShotSprites());
    }

    GunShotFlashSprites ResolveGunShotSprites()
    {
        if (gunShotSprites != null)
            return gunShotSprites;

#if UNITY_EDITOR
        return UnityEditor.AssetDatabase.LoadAssetAtPath<GunShotFlashSprites>(
            "Assets/Materials/GunShotAnim/GunShotFlashSprites.asset");
#else
        return Resources.Load<GunShotFlashSprites>("GunShotAnim/GunShotFlashSprites");
#endif
    }
}
