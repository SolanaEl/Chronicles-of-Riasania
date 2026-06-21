using System;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;
#if UNITY_EDITOR
using UnityEditor;
#endif

[RequireComponent(typeof(Image))]
[ExecuteAlways]
public class UISpriteAnimation : MonoBehaviour
{
    [SerializeField] private Sprite[] frames;
    [SerializeField] private float frameRate = 8f;
    [SerializeField] private string autoLoadFolder = "Assets/MenuUI";
    [SerializeField] private string autoLoadNamePrefix = "FireFrame";

    private Image image;
    private int frameIndex;
    private float timer;

    void Awake()
    {
        image = GetComponent<Image>();
        RefreshFrames();

        if (frames != null && frames.Length > 0 && image != null)
            image.sprite = frames[0];
    }

    void Update()
    {
        if (!Application.isPlaying)
            return;

        if (frames == null || frames.Length == 0 || image == null)
            return;

        timer += Time.deltaTime;
        if (timer < 1f / frameRate)
            return;

        timer = 0f;
        frameIndex = (frameIndex + 1) % frames.Length;
        image.sprite = frames[frameIndex];
    }

    void RefreshFrames()
    {
        Sprite[] loaded = LoadFireFramesFromFolder();
        if (loaded != null && loaded.Length > 0)
            frames = loaded;
    }

    Sprite[] LoadFireFramesFromFolder()
    {
#if UNITY_EDITOR
        if (string.IsNullOrEmpty(autoLoadFolder))
            return null;

        return AssetDatabase.FindAssets($"{autoLoadNamePrefix} t:Sprite", new[] { autoLoadFolder })
            .Select(AssetDatabase.GUIDToAssetPath)
            .OrderBy(GetFrameNumber)
            .ThenBy(path => path)
            .Select(path => AssetDatabase.LoadAssetAtPath<Sprite>(path))
            .Where(sprite => sprite != null)
            .ToArray();
#else
        if (frames != null && frames.Length > 0)
            return frames;

        Sprite[] loaded = Resources.LoadAll<Sprite>("MenuUI");
        if (loaded == null || loaded.Length == 0)
            return null;

        return loaded
            .Where(sprite => sprite != null && sprite.name.StartsWith(autoLoadNamePrefix, StringComparison.OrdinalIgnoreCase))
            .OrderBy(sprite => GetFrameNumber(sprite.name))
            .ThenBy(sprite => sprite.name)
            .ToArray();
#endif
    }

    static int GetFrameNumber(string path)
    {
        Match match = Regex.Match(path, @"FireFrame(\d+)", RegexOptions.IgnoreCase);
        return match.Success ? int.Parse(match.Groups[1].Value) : int.MaxValue;
    }

#if UNITY_EDITOR
    void OnValidate()
    {
        if (image == null)
            image = GetComponent<Image>();

        RefreshFrames();

        if (frames != null && frames.Length > 0 && image != null)
            image.sprite = frames[0];
    }
#endif
}
