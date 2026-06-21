using UnityEngine;
using UnityEngine.UI;
using TMPro;

public partial class WeaponShooting
{
    public void AddDamageBonus(float amount)
    {
        damageBonus = Mathf.Max(0f, damageBonus + amount);
    }

    public void ReduceReloadCooldown(float seconds)
    {
        if (seconds <= 0f)
            return;

        SetReloadCooldownReduction(reloadCooldownReduction + seconds);
    }

    public void SetReloadCooldownReduction(float totalReduction)
    {
        totalReduction = Mathf.Max(0f, totalReduction);
        float delta = Mathf.Max(0f, totalReduction - reloadCooldownReduction);
        reloadCooldownReduction = totalReduction;

        if (isReloading && delta > 0f)
            nextReloadTime = Mathf.Max(Time.time, nextReloadTime - delta);

        UpdateUI();
        UpdateCooldownUI();
    }

    float GetReloadCooldownReduction()
    {
        if (PlayerController.Instance != null)
            return PlayerController.Instance.SkillCooldownReduction;

        return reloadCooldownReduction;
    }

    public void ApplyPermanentReloadReduction(float seconds)
    {
        if (seconds <= 0f || permanentReloadReductionApplied)
            return;

        permanentReloadReductionApplied = true;
        reloadCooldown = Mathf.Max(0.5f, reloadCooldown - seconds);

        if (isReloading)
            nextReloadTime = Mathf.Min(nextReloadTime, Time.time + reloadCooldown);

        UpdateUI();
        UpdateCooldownUI();
    }

    public void ApplyReloadBonusFromPlayer()
    {
        if (PlayerController.Instance != null)
            reloadCooldownReduction = PlayerController.Instance.SkillCooldownReduction;

        if (isReloading)
        {
            float effective = GetEffectiveReloadCooldown();
            nextReloadTime = Mathf.Min(nextReloadTime, Time.time + effective);
        }

        UpdateUI();
        UpdateCooldownUI();
    }

    public float EffectiveReloadCooldown => GetEffectiveReloadCooldown();

    float GetEffectiveReloadCooldown()
    {
        return Mathf.Max(0.5f, reloadCooldown);
    }

    float GetEffectiveBulletDamage()
    {
        return Mathf.Max(1f, bulletDamage + damageBonus);
    }

    private void UpdateUI()
    {
        if (iconImage != null)
            iconImage.color = isReloading ? inactiveColor : activeColor;
    }

    private void UpdateCooldownUI()
    {
        if (cooldownText == null) return;

        if (isReloading)
        {
            float timeLeft = nextReloadTime - Time.time;
            int secondsLeft = Mathf.Clamp(Mathf.CeilToInt(timeLeft), 1, 5);
            cooldownText.text = secondsLeft.ToString();
            cooldownText.color = Color.white;
        }
        else
        {
            cooldownText.text = "";
            cooldownText.color = Color.white;
        }
    }
}
