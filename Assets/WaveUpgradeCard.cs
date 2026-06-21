using System;
using UnityEngine;
using UnityEngine.EventSystems;

[DisallowMultipleComponent]
public class WaveUpgradeCard : MonoBehaviour, IPointerClickHandler, IPointerDownHandler
{
    Action onChosen;

    public void Configure(Action chooseAction)
    {
        onChosen = chooseAction;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        TryChoose(eventData);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        TryChoose(eventData);
    }

    void TryChoose(PointerEventData eventData)
    {
        if (eventData != null && eventData.button != PointerEventData.InputButton.Left)
            return;

        onChosen?.Invoke();
    }
}
