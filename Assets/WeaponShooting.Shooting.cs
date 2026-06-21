using UnityEngine;

public partial class WeaponShooting
{
    void Update()
    {
        if (!gameObject.activeInHierarchy) return;

        if (PlayerController.Instance != null && PlayerController.Instance.IsGameplayPaused)
            return;

        if (WaveUpgradeManager.Instance != null && WaveUpgradeManager.Instance.IsActive)
            return;

        if (isReloading && Time.time >= nextReloadTime)
        {
            isReloading = false;
            UpdateUI();
        }

        UpdateCooldownUI();

        if (Input.GetButton("Fire1") && Time.time >= nextFireTime && !isReloading)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    private Vector3 GetAimScreenPoint()
    {
        if (crosshair != null)
        {
            var rect = crosshair.transform as RectTransform;
            if (rect != null)
                return rect.position;
        }

        return Input.mousePosition;
    }

    private Vector3 GetShootDirection()
    {
        Ray aimRay = playerCamera.ScreenPointToRay(GetAimScreenPoint());
        Vector3 targetPoint = aimRay.GetPoint(aimRange);

        if (Physics.Raycast(aimRay, out RaycastHit hit, aimRange, aimLayers, QueryTriggerInteraction.Ignore))
        {
            if (hit.collider.GetComponentInParent<PlayerController>() == null)
                targetPoint = hit.point;
        }

        Vector3 direction = targetPoint - firePoint.position;
        if (direction.sqrMagnitude < 0.0001f)
            direction = aimRay.direction;

        return direction.normalized;
    }

    private void Shoot()
    {
        if (!gameObject.activeInHierarchy || firePoint == null || playerCamera == null || bulletPrefab == null) return;

        Vector3 aimDir = GetShootDirection();
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.LookRotation(aimDir));

        Rigidbody rb = bullet.GetComponent<Rigidbody>();

        if (rb != null)
            rb.velocity = aimDir * bulletSpeed;

        Collider bulletCol = bullet.GetComponent<Collider>();
        if (bulletCol != null)
        {
            Collider[] ownerColliders = GetComponentsInParent<Collider>();
            foreach (Collider ownerCollider in ownerColliders)
            {
                if (ownerCollider != null)
                    Physics.IgnoreCollision(bulletCol, ownerCollider);
            }
        }

        Bullet bulletComponent = bullet.GetComponent<Bullet>();
        if (bulletComponent != null)
            bulletComponent.SetDamage(GetEffectiveBulletDamage());

        if (animator != null) animator.SetTrigger("Shoot");

        if (gunShotFlash != null) gunShotFlash.Play();

        if (weaponSway != null) weaponSway.ApplyRecoil();

        GameMusic.PlayShot();

        StartReload();
    }

    private void StartReload()
    {
        isReloading = true;
        nextReloadTime = Time.time + GetEffectiveReloadCooldown();
        UpdateUI();
    }
}
