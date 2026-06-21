using System.IO;
using UnityEditor;
using UnityEngine;

public static class BuildResourcesSync
{
    const string MusicSource = "Assets/Music";
    const string MusicTarget = "Assets/Resources/Music";
    const string MenuUiSource = "Assets/MenuUI";
    const string MenuUiTarget = "Assets/Resources/MenuUI";
    const string GunShotSource = "Assets/Materials/GunShotAnim/GunShotFlashSprites.asset";
    const string GunShotTarget = "Assets/Resources/GunShotAnim/GunShotFlashSprites.asset";
    const string PranikSource = "Assets/Prefabs/PranikPickup.prefab";
    const string PranikTarget = "Assets/Resources/Prefabs/PranikPickup.prefab";

    public static void SyncAll()
    {
        EnsureFolder("Assets/Resources");
        EnsureFolder(MusicTarget);
        EnsureFolder(MenuUiTarget);
        EnsureFolder("Assets/Resources/MenuUI/gamemenuset");
        EnsureFolder("Assets/Resources/MenuUI/settings");
        EnsureFolder("Assets/Resources/GunShotAnim");
        EnsureFolder("Assets/Resources/Models/Materials");
        EnsureFolder("Assets/Resources/Prefabs");

        CopyMusicFiles();
        CopyDirectoryFiles($"{MenuUiSource}/gamemenuset", $"{MenuUiTarget}/gamemenuset");
        CopyDirectoryFiles($"{MenuUiSource}/settings", $"{MenuUiTarget}/settings");
        CopyMenuUiRootSprites();
        CopyAsset("Assets/Models/Materials/stone1.mat", "Assets/Resources/Models/Materials/stone1.mat");
        CopyAsset("Assets/Models/Materials/stone2.mat", "Assets/Resources/Models/Materials/stone2.mat");
        CopyAsset(GunShotSource, GunShotTarget);
        CopyAsset(PranikSource, PranikTarget);

        AssetDatabase.Refresh();
        AssetDatabase.SaveAssets();
        Debug.Log("BuildResourcesSync: ресурсы для сборки синхронизированы.");
    }

    static void CopyMusicFiles()
    {
        if (!Directory.Exists(MusicSource))
            return;

        foreach (string file in Directory.GetFiles(MusicSource, "*.ogg"))
            CopyFileWithMeta(file, MusicTarget);
    }

    static void CopyMenuUiRootSprites()
    {
        if (!Directory.Exists(MenuUiSource))
            return;

        foreach (string file in Directory.GetFiles(MenuUiSource, "*.png"))
            CopyFileWithMeta(file, MenuUiTarget);
    }

    static void CopyDirectoryFiles(string sourceDir, string targetDir)
    {
        if (!Directory.Exists(sourceDir))
            return;

        EnsureFolder(targetDir);

        foreach (string file in Directory.GetFiles(sourceDir))
        {
            if (file.EndsWith(".meta"))
                continue;

            CopyFileWithMeta(file, targetDir);
        }
    }

    static void CopyFileWithMeta(string sourceFile, string targetDir)
    {
        string fileName = Path.GetFileName(sourceFile);
        string targetFile = Path.Combine(targetDir, fileName).Replace('\\', '/');
        CopyAsset(sourceFile, targetFile);
    }

    static void CopyAsset(string sourcePath, string targetPath)
    {
        sourcePath = sourcePath.Replace('\\', '/');
        targetPath = targetPath.Replace('\\', '/');

        if (!File.Exists(sourcePath))
            return;

        EnsureFolder(Path.GetDirectoryName(targetPath)?.Replace('\\', '/'));

        if (sourcePath == targetPath)
            return;

        if (AssetDatabase.LoadAssetAtPath<Object>(sourcePath) == null && !File.Exists(sourcePath))
            return;

        if (AssetDatabase.CopyAsset(sourcePath, targetPath))
            return;

        File.Copy(sourcePath, targetPath, true);
        string sourceMeta = sourcePath + ".meta";
        string targetMeta = targetPath + ".meta";
        if (File.Exists(sourceMeta))
            File.Copy(sourceMeta, targetMeta, true);
    }

    static void EnsureFolder(string path)
    {
        path = path.Replace('\\', '/');
        if (AssetDatabase.IsValidFolder(path))
            return;

        string parent = Path.GetDirectoryName(path)?.Replace('\\', '/');
        string folderName = Path.GetFileName(path);
        if (string.IsNullOrEmpty(parent) || string.IsNullOrEmpty(folderName))
            return;

        EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, folderName);
    }
}
