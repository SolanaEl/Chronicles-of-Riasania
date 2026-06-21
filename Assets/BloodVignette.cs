using UnityEngine;
using UnityEngine.UI;

public class BloodVignette : MonoBehaviour
{
    [Header("Настройки")]
    [SerializeField] private float fadeSpeed = 2f;
    [SerializeField] private float maxAlpha = 0.6f;
    [SerializeField] private float minAlpha = 0f;

    private Image bloodImage;
    private float currentAlpha;
    private bool isFadingIn;
    private bool isFadingOut;

    void Start()
    {
        bloodImage = GetComponent<Image>();
        currentAlpha = minAlpha;
        SetAlpha(currentAlpha);
    }

    void Update()
    {
        if (isFadingIn)
        {
            currentAlpha += fadeSpeed * Time.deltaTime;
            if (currentAlpha >= maxAlpha)
            {
                currentAlpha = maxAlpha;
                isFadingIn = false;
                isFadingOut = true;
            }
            SetAlpha(currentAlpha);
        }
        else if (isFadingOut)
        {
            currentAlpha -= fadeSpeed * Time.deltaTime;
            if (currentAlpha <= minAlpha)
            {
                currentAlpha = minAlpha;
                isFadingOut = false;
            }
            SetAlpha(currentAlpha);
        }
    }

    public void ShowBlood()
    {
        isFadingIn = true;
        isFadingOut = false;
    }

    private void SetAlpha(float alpha)
    {
        Color color = bloodImage.color;
        color.a = alpha;
        bloodImage.color = color;
    }
}