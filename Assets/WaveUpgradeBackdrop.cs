using UnityEngine;
using UnityEngine.UI;

[ExecuteAlways]
[DisallowMultipleComponent]
[RequireComponent(typeof(RawImage))]
public class WaveUpgradeBackdrop : MonoBehaviour
{
    [SerializeField] private Color blurTint = new Color(0.25f, 0.25f, 0.25f, 1f);

    public Color BlurTint => blurTint;

    RawImage rawImage;

    void OnEnable()
    {
        rawImage = GetComponent<RawImage>();
        ApplyTint();
    }

    void OnValidate()
    {
        rawImage = GetComponent<RawImage>();
        ApplyTint();
    }

    public void ApplyTint()
    {
        if (rawImage == null)
            rawImage = GetComponent<RawImage>();

        if (rawImage != null)
            rawImage.color = blurTint;
    }
}
