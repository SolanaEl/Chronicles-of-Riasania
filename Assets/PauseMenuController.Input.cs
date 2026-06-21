using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public partial class PauseMenuController
{
    void UpdateCursorForPauseButton()
    {
        if (pauseToggleButton == null)
            return;

        if (IsPointerOverPauseButton())
            UnlockCursor();
        else if (!Input.GetMouseButton(0))
            LockCursorForGameplay();
    }

    bool IsPointerOverPauseButton()
    {
        if (pauseToggleButton == null)
            return false;

        if (EventSystem.current == null)
            return false;

        PointerEventData pointer = new PointerEventData(EventSystem.current)
        {
            position = Input.mousePosition
        };

        var results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(pointer, results);

        foreach (RaycastResult result in results)
        {
            if (result.gameObject == null)
                continue;

            if (result.gameObject == pauseToggleButton.gameObject ||
                result.gameObject.transform.IsChildOf(pauseToggleButton.transform))
                return true;
        }

        return false;
    }

    static void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    static void LockCursorForGameplay()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
