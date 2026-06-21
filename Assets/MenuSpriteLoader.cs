using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public static class MenuSpriteLoader
{
    public static Sprite Load(string fileName)
    {
#if UNITY_EDITOR
        string path = $"Assets/MenuUI/{fileName}.png";
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (sprite != null)
            return sprite;

        Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        return CreateSpriteFromTexture(texture);
#else
        Sprite sprite = Resources.Load<Sprite>($"MenuUI/{fileName}");
        if (sprite != null)
            return sprite;

        Texture2D texture = Resources.Load<Texture2D>($"MenuUI/{fileName}");
        return CreateSpriteFromTexture(texture);
#endif
    }

    public static Sprite LoadGameMenu(string fileName)
    {
#if UNITY_EDITOR
        string path = $"Assets/MenuUI/gamemenuset/{fileName}.png";
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (sprite != null)
            return sprite;

        Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        return CreateSpriteFromTexture(texture);
#else
        Sprite sprite = Resources.Load<Sprite>($"MenuUI/gamemenuset/{fileName}");
        if (sprite != null)
            return sprite;

        Texture2D texture = Resources.Load<Texture2D>($"MenuUI/gamemenuset/{fileName}");
        return CreateSpriteFromTexture(texture);
#endif
    }

    public static Sprite LoadControlsContent()
    {
        Sprite sprite = LoadSettings("управление (2)");
        if (sprite != null)
            return sprite;

        return Load("управление");
    }

    public static Sprite LoadSettings(string fileName)
    {
#if UNITY_EDITOR
        string path = $"Assets/MenuUI/settings/{fileName}.png";
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (sprite != null)
            return sprite;

        Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        return CreateSpriteFromTexture(texture);
#else
        Sprite sprite = Resources.Load<Sprite>($"MenuUI/settings/{fileName}");
        if (sprite != null)
            return sprite;

        Texture2D texture = Resources.Load<Texture2D>($"MenuUI/settings/{fileName}");
        return CreateSpriteFromTexture(texture);
#endif
    }

    static Sprite CreateSpriteFromTexture(Texture2D texture)
    {
        if (texture == null)
            return null;

        return Sprite.Create(
            texture,
            new Rect(0f, 0f, texture.width, texture.height),
            new Vector2(0.5f, 0.5f),
            100f);
    }
}
