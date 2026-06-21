using UnityEngine;

public static class PauseScreenBlur
{
    const string ShaderName = "Hidden/Chronicles/FullscreenBlur";

    static Material blurMaterial;

    public static Texture2D Blur(Texture2D source, float blurSize, int passes)
    {
        if (source == null)
            return null;

        if (blurMaterial == null)
        {
            Shader shader = Shader.Find(ShaderName);
            if (shader == null)
            {
                Debug.LogWarning("Шейдер размытия не найден.");
                return source;
            }

            blurMaterial = new Material(shader);
        }

        int width = source.width;
        int height = source.height;
        if (width <= 0 || height <= 0)
            return source;

        RenderTexture bufferA = RenderTexture.GetTemporary(width, height, 0, RenderTextureFormat.ARGB32);
        RenderTexture bufferB = RenderTexture.GetTemporary(width, height, 0, RenderTextureFormat.ARGB32);
        bufferA.filterMode = FilterMode.Bilinear;
        bufferB.filterMode = FilterMode.Bilinear;

        Graphics.Blit(source, bufferA);
        blurMaterial.SetFloat("_BlurSize", blurSize);

        RenderTexture from = bufferA;
        RenderTexture to = bufferB;
        int passCount = Mathf.Max(1, passes);
        for (int i = 0; i < passCount; i++)
        {
            Graphics.Blit(from, to, blurMaterial);
            RenderTexture swap = from;
            from = to;
            to = swap;
        }

        Texture2D result = new Texture2D(width, height, TextureFormat.RGBA32, false);
        RenderTexture previous = RenderTexture.active;
        RenderTexture.active = from;
        result.ReadPixels(new Rect(0f, 0f, width, height), 0, 0);
        result.Apply();
        RenderTexture.active = previous;

        RenderTexture.ReleaseTemporary(bufferA);
        RenderTexture.ReleaseTemporary(bufferB);
        return result;
    }
}
