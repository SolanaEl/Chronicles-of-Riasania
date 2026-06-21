using UnityEngine;
using UnityEngine.UI;

[ExecuteAlways]
[DisallowMultipleComponent]
[RequireComponent(typeof(Image))]
public class WaveUpgradeDarkOverlay : MonoBehaviour
{
    [SerializeField] private Color overlayColor = new Color(0f, 0f, 0f, 0.45f);

    public Color OverlayColor => overlayColor;

    Image overlayImage;

    void OnEnable()
    {
        overlayImage = GetComponent<Image>();
        ApplyColor();
    }

    void OnValidate()
    {
        overlayImage = GetComponent<Image>();
        ApplyColor();
    }

    public void ApplyColor()
    {
        if (overlayImage == null)
            overlayImage = GetComponent<Image>();

        if (overlayImage != null)
            overlayImage.color = overlayColor;
    }
}
