using System;
using UnityEngine;
using UnityEngine.UI;

public partial class WaveUpgradeManager
{
    void ConfigureCardsForWave(int clearedWave)
    {
        if (clearedWave == 1)
        {
            ApplySprite(leftButton, MenuSpriteLoader.LoadGameMenu("PlusAttack"));
            ApplySprite(rightButton, MenuSpriteLoader.LoadGameMenu("PlusSpeed"));
            leftAction = ApplyAttackUpgrade;
            rightAction = ApplySpeedUpgrade;
        }
        else
        {
            ApplySprite(leftButton, MenuSpriteLoader.LoadGameMenu("PlusHP"));
            ApplySprite(rightButton, MenuSpriteLoader.LoadGameMenu("MinCD"));
            leftAction = ApplyHealthUpgrade;
            rightAction = ApplyCooldownUpgrade;
        }

        BindCard(leftButton, leftAction);
        BindCard(rightButton, rightAction);
    }

    void BindCard(Button button, Action fallbackAction)
    {
        if (button == null || fallbackAction == null)
            return;

        button.interactable = true;
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => ChooseUpgrade(ResolveActionForButton(button, fallbackAction)));

        WaveUpgradeCard card = button.GetComponent<WaveUpgradeCard>();
        if (card == null)
            card = button.gameObject.AddComponent<WaveUpgradeCard>();

        card.Configure(() => ChooseUpgrade(ResolveActionForButton(button, fallbackAction)));
    }

    Action ResolveActionForButton(Button button, Action fallbackAction)
    {
        if (button == null)
            return fallbackAction;

        Image image = button.GetComponent<Image>();
        if (image == null)
            image = button.targetGraphic as Image;

        if (image != null && image.sprite != null)
        {
            string spriteName = image.sprite.name;
            if (spriteName.IndexOf("MinCD", StringComparison.OrdinalIgnoreCase) >= 0)
                return ApplyCooldownUpgrade;
            if (spriteName.IndexOf("PlusHP", StringComparison.OrdinalIgnoreCase) >= 0)
                return ApplyHealthUpgrade;
            if (spriteName.IndexOf("PlusAttack", StringComparison.OrdinalIgnoreCase) >= 0)
                return ApplyAttackUpgrade;
            if (spriteName.IndexOf("PlusSpeed", StringComparison.OrdinalIgnoreCase) >= 0)
                return ApplySpeedUpgrade;
        }

        return fallbackAction;
    }

    static void ApplySprite(Button button, Sprite sprite)
    {
        if (button == null)
            return;

        Image image = button.targetGraphic as Image;
        if (image == null)
            image = button.GetComponent<Image>();

        if (image == null)
            return;

        image.sprite = sprite;
        image.preserveAspect = true;
        image.type = Image.Type.Simple;
        image.raycastTarget = true;
    }

    void ApplyAttackUpgrade()
    {
        WeaponShooting weapon = FindObjectOfType<WeaponShooting>();
        if (weapon != null)
            weapon.AddDamageBonus(150f);
    }

    void ApplySpeedUpgrade()
    {
        PlayerController player = PlayerController.Instance ?? FindObjectOfType<PlayerController>();
        if (player != null)
            player.AddMoveSpeed(10f);
    }

    void ApplyHealthUpgrade()
    {
        PlayerController player = PlayerController.Instance ?? FindObjectOfType<PlayerController>();
        if (player != null)
            player.AddMaxHealth(1500f);
    }

    void ApplyCooldownUpgrade()
    {
        const float reduction = 2f;

        foreach (DashSkill dash in FindObjectsOfType<DashSkill>())
            dash.ApplyPermanentCooldownReduction(reduction);

        foreach (WeaponShooting weapon in FindObjectsOfType<WeaponShooting>())
            weapon.ApplyPermanentReloadReduction(reduction);
    }
}
