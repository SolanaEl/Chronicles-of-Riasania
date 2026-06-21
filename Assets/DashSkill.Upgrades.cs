using UnityEngine;
using UnityEngine.UI;
using TMPro;

public partial class DashSkill
{
    public void ReduceCooldown(float seconds)
    {
        if (seconds <= 0f)
            return;

        SetCooldownReduction(cooldownReduction + seconds);
    }

    public void SetCooldownReduction(float totalReduction)
    {
        totalReduction = Mathf.Max(0f, totalReduction);
        float delta = Mathf.Max(0f, totalReduction - cooldownReduction);
        cooldownReduction = totalReduction;

        if (cooldownTimer > 0f && delta > 0f)
            cooldownTimer = Mathf.Max(0f, cooldownTimer - delta);

        UpdateUI();
    }

    float GetCooldownReduction()
    {
        if (PlayerController.Instance != null)
            return PlayerController.Instance.SkillCooldownReduction;

        return cooldownReduction;
    }

    public void ApplyPermanentCooldownReduction(float seconds)
    {
        if (seconds <= 0f || permanentCooldownApplied)
            return;

        permanentCooldownApplied = true;
        dashCooldown = Mathf.Max(0.5f, dashCooldown - seconds);

        if (cooldownTimer > dashCooldown)
            cooldownTimer = dashCooldown;

        UpdateUI();
    }

    public void ApplyCooldownBonusFromPlayer()
    {
        if (PlayerController.Instance != null)
            cooldownReduction = PlayerController.Instance.SkillCooldownReduction;

        float effective = GetEffectiveCooldown();
        if (cooldownTimer > effective)
            cooldownTimer = effective;

        UpdateUI();
    }

    public float EffectiveCooldown => GetEffectiveCooldown();

    float GetEffectiveCooldown()
    {
        return Mathf.Max(0.5f, dashCooldown);
    }

    void UpdateUI()
    {
        bool isReady = cooldownTimer <= 0f && !isDashing;

        if (iconImage)
            iconImage.color = isReady ? Color.white : Color.gray;

        if (cooldownText)
        {
            if (isReady)
                cooldownText.text = "";
            else if (cooldownTimer > 0f)
                cooldownText.text = Mathf.Ceil(cooldownTimer).ToString();
            else
                cooldownText.text = "";
        }
    }
}
