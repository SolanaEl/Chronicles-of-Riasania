using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public partial class GunShotFlash
{
    void RefreshFrames()
    {
        if (frames != null && frames.Length > 0)
            return;

        if (spriteSet != null && spriteSet.frames != null && spriteSet.frames.Length > 0)
        {
            frames = spriteSet.frames;
            return;
        }

#if UNITY_EDITOR
        Sprite[] editorFrames = LoadSpritesFromFolder(editorSpritesFolder);
        if (editorFrames.Length > 0)
            frames = editorFrames;
#endif
    }

#if UNITY_EDITOR
    Sprite[] LoadSpritesFromFolder(string folder)
    {
        if (string.IsNullOrEmpty(folder))
            return System.Array.Empty<Sprite>();

        return AssetDatabase.FindAssets("t:Sprite", new[] { folder })
            .Select(AssetDatabase.GUIDToAssetPath)
            .OrderBy(GetFrameNumberFromPath)
            .ThenBy(path => path)
            .Select(path => AssetDatabase.LoadAssetAtPath<Sprite>(path))
            .Where(sprite => sprite != null)
            .ToArray();
    }
#endif

    static int GetFrameNumberFromPath(string path)
    {
        return GetFrameNumber(Path.GetFileNameWithoutExtension(path));
    }

    static int GetFrameNumber(string name)
    {
        Match match = Regex.Match(name, @"Ресурс\s*(\d+)", RegexOptions.IgnoreCase);
        if (match.Success)
            return int.Parse(match.Groups[1].Value);

        match = Regex.Match(name, @"(\d+)");
        return match.Success ? int.Parse(match.Groups[1].Value) : int.MaxValue;
    }

    public static int GetFrameNumberForSetup(string path)
    {
        return GetFrameNumber(Path.GetFileNameWithoutExtension(path));
    }

#if UNITY_EDITOR
    void OnValidate()
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer != null)
            spriteRenderer.sortingOrder = sortingOrder;

        Sprite[] editorFrames = LoadSpritesFromFolder(editorSpritesFolder);
        if (editorFrames.Length > 0)
            frames = editorFrames;
    }
#endif
}
