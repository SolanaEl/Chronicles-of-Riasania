using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
#if UNITY_EDITOR
using UnityEditor;
#endif

public partial class MenuTwilightLights : MonoBehaviour
{
    [SerializeField] private Sprite lightSprite;
    [SerializeField] private int lightCount = 10;
    [SerializeField] private Vector2 sizeRange = new Vector2(50f, 140f);
    [SerializeField] private Vector2 speedRange = new Vector2(12f, 35f);
    [SerializeField] private float minAlpha = 0.12f;
    [SerializeField] private float maxAlpha = 0.45f;
    [SerializeField] private float driftAmplitude = 18f;
    [SerializeField] private float driftFrequency = 0.35f;

    private readonly List<LightPoint> lights = new List<LightPoint>();
    private RectTransform area;
    private float areaWidth;
    private float areaHeight;

    private class LightPoint
    {
        public RectTransform Transform;
        public Image Image;
        public Vector2 Velocity;
        public float Phase;
        public float BaseAlpha;
        public float PulseSpeed;
    }

    void Awake()
    {
        area = GetComponent<RectTransform>();
        EnsureSprite();
        CreateLights();
    }

    void Update()
    {
        if (lights.Count == 0)
            return;

        areaWidth = area.rect.width;
        areaHeight = area.rect.height;

        if (areaWidth <= 0f || areaHeight <= 0f)
            return;

        float dt = Time.deltaTime;
        float time = Time.time;

        foreach (LightPoint light in lights)
        {
            Vector2 pos = light.Transform.anchoredPosition;
            pos += light.Velocity * dt;
            pos.y += Mathf.Sin(time * driftFrequency + light.Phase) * driftAmplitude * dt;

            light.Transform.anchoredPosition = pos;

            float margin = 180f;
            if (pos.x > areaWidth * 0.5f + margin || pos.x < -areaWidth * 0.5f - margin ||
                pos.y > areaHeight * 0.5f + margin || pos.y < -areaHeight * 0.5f - margin)
            {
                ResetLight(light, randomEdge: true);
                continue;
            }

            float pulse = 0.75f + 0.25f * Mathf.Sin(time * light.PulseSpeed * 1.3f + light.Phase);
            Color color = light.Image.color;
            color.a = light.BaseAlpha * pulse;
            light.Image.color = color;
        }
    }
}
