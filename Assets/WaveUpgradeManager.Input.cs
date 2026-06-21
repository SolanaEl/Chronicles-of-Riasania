using System;
using UnityEngine;
using UnityEngine.UI;

public partial class WaveUpgradeManager
{
    void HandlePointerClick()
    {
        ChooseUpgrade(ResolveClickedAction());
    }

    Action ResolveClickedAction()
    {
        Button clicked = ResolveClickedButton();
        if (clicked == leftButton)
            return ResolveActionForButton(leftButton, leftAction);
        if (clicked == rightButton)
            return ResolveActionForButton(rightButton, rightAction);
        return GetNearestCardAction();
    }

    Button ResolveClickedButton()
    {
        bool hitLeft = IsPointerOverButton(leftButton);
        bool hitRight = IsPointerOverButton(rightButton);

        if (hitLeft && hitRight)
            return GetPointerDistanceSqr(leftButton) <= GetPointerDistanceSqr(rightButton) ? leftButton : rightButton;
        if (hitLeft)
            return leftButton;
        if (hitRight)
            return rightButton;

        return GetPointerDistanceSqr(leftButton) <= GetPointerDistanceSqr(rightButton) ? leftButton : rightButton;
    }

    Action GetNearestCardAction()
    {
        Button nearest = GetPointerDistanceSqr(leftButton) <= GetPointerDistanceSqr(rightButton)
            ? leftButton
            : rightButton;

        if (nearest == leftButton)
            return ResolveActionForButton(leftButton, leftAction);
        return ResolveActionForButton(rightButton, rightAction);
    }

    bool IsPointerOverButton(Button button)
    {
        if (button == null || !button.gameObject.activeInHierarchy)
            return false;

        RectTransform rect = button.transform as RectTransform;
        if (rect == null)
            return false;

        Camera eventCamera = GetEventCamera(rect);
        Vector2 screenPoint = Input.mousePosition;

        if (RectTransformUtility.RectangleContainsScreenPoint(rect, screenPoint, eventCamera))
            return true;

        return RectTransformUtility.ScreenPointToLocalPointInRectangle(
            rect,
            screenPoint,
            eventCamera,
            out Vector2 localPoint) && rect.rect.Contains(localPoint);
    }

    float GetPointerDistanceSqr(Button button)
    {
        if (button == null)
            return float.MaxValue;

        RectTransform rect = button.transform as RectTransform;
        if (rect == null)
            return float.MaxValue;

        Vector3[] corners = new Vector3[4];
        rect.GetWorldCorners(corners);
        Vector2 center = (corners[0] + corners[2]) * 0.5f;
        Camera eventCamera = GetEventCamera(rect);
        Vector2 screenCenter = RectTransformUtility.WorldToScreenPoint(eventCamera, center);
        Vector2 delta = screenCenter - (Vector2)Input.mousePosition;
        return delta.sqrMagnitude;
    }

    static Camera GetEventCamera(RectTransform rect)
    {
        Canvas canvas = rect.GetComponentInParent<Canvas>();
        if (canvas == null || canvas.renderMode == RenderMode.ScreenSpaceOverlay)
            return null;

        return canvas.worldCamera;
    }
}
