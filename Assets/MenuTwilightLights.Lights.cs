using UnityEngine;
using UnityEngine.UI;
#if UNITY_EDITOR
using UnityEditor;
#endif

public partial class MenuTwilightLights
{
    void EnsureSprite()
    {
        if (lightSprite != null)
            return;

#if UNITY_EDITOR
        lightSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/MenuUI/svetvmenu.png");
#endif
        if (lightSprite == null)
            lightSprite = Resources.Load<Sprite>("MenuUI/svetvmenu");
    }

    void CreateLights()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
            Destroy(transform.GetChild(i).gameObject);

        lights.Clear();

        for (int i = 0; i < lightCount; i++)
        {
            GameObject obj = new GameObject($"TwilightLight_{i + 1}", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            obj.transform.SetParent(transform, false);

            RectTransform rt = obj.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);

            float size = Random.Range(sizeRange.x, sizeRange.y);
            rt.sizeDelta = new Vector2(size, size);

            Image image = obj.GetComponent<Image>();
            image.sprite = lightSprite;
            image.raycastTarget = false;
            image.preserveAspect = true;

            LightPoint point = new LightPoint
            {
                Transform = rt,
                Image = image,
                Phase = Random.Range(0f, Mathf.PI * 2f),
                PulseSpeed = Random.Range(0.6f, 1.4f)
            };

            ResetLight(point, randomEdge: false);
            lights.Add(point);
        }
    }

    void ResetLight(LightPoint light, bool randomEdge)
    {
        areaWidth = Mathf.Max(area.rect.width, 1920f);
        areaHeight = Mathf.Max(area.rect.height, 1080f);

        float halfW = areaWidth * 0.5f;
        float halfH = areaHeight * 0.5f;

        Vector2 pos;
        Vector2 velocity;

        if (randomEdge)
        {
            int edge = Random.Range(0, 4);
            switch (edge)
            {
                case 0:
                    pos = new Vector2(-halfW - 120f, Random.Range(-halfH, halfH));
                    velocity = new Vector2(Random.Range(speedRange.x, speedRange.y), Random.Range(-8f, 8f));
                    break;
                case 1:
                    pos = new Vector2(halfW + 120f, Random.Range(-halfH, halfH));
                    velocity = new Vector2(-Random.Range(speedRange.x, speedRange.y), Random.Range(-8f, 8f));
                    break;
                case 2:
                    pos = new Vector2(Random.Range(-halfW, halfW), halfH + 120f);
                    velocity = new Vector2(Random.Range(-10f, 10f), -Random.Range(speedRange.x * 0.6f, speedRange.y * 0.8f));
                    break;
                default:
                    pos = new Vector2(Random.Range(-halfW, halfW), -halfH - 120f);
                    velocity = new Vector2(Random.Range(-10f, 10f), Random.Range(speedRange.x * 0.6f, speedRange.y * 0.8f));
                    break;
            }
        }
        else
        {
            pos = new Vector2(Random.Range(-halfW, halfW), Random.Range(-halfH, halfH));
            float angle = Random.Range(0f, Mathf.PI * 2f);
            float speed = Random.Range(speedRange.x, speedRange.y);
            velocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * speed;
        }

        light.Transform.anchoredPosition = pos;
        light.Velocity = velocity;
        light.BaseAlpha = Random.Range(minAlpha, maxAlpha);

        Color color = light.Image.color;
        color.r = 1f;
        color.g = 1f;
        color.b = 1f;
        color.a = light.BaseAlpha;
        light.Image.color = color;
    }
}
