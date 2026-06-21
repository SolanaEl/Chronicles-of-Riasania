using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class ProjectBuildRunner
{
    const string ProductName = "Chronicles of Riasania";
    const string Win64Output = "Builds/Windows/ChroniclesOfRiasania.exe";

    [MenuItem("Build/Windows 64-bit")]
    public static void BuildWindows64FromMenu()
    {
        BuildWindows64();
    }

    public static void BuildWindows64()
    {
        BuildResourcesSync.SyncAll();
        IncludeBlurShadersInGraphicsSettings();

        string[] scenes = EditorBuildSettings.scenes
            .Where(scene => scene.enabled)
            .Select(scene => scene.path)
            .ToArray();

        if (scenes.Length == 0)
        {
            Debug.LogError("ProjectBuildRunner: в Build Settings нет активных сцен.");
            EditorApplication.Exit(1);
            return;
        }

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = Win64Output,
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        BuildSummary summary = report.summary;

        if (summary.result == BuildResult.Succeeded)
            Debug.Log($"ProjectBuildRunner: сборка готова -> {Win64Output}");
        else
            Debug.LogError($"ProjectBuildRunner: ошибка сборки ({summary.result}).");

        if (Application.isBatchMode)
            EditorApplication.Exit(summary.result == BuildResult.Succeeded ? 0 : 1);
    }

    public static void BuildWindows32()
    {
        Debug.LogWarning(
            "Unity 2022.3 не поддерживает 32-bit Windows (Win32). " +
            "Собираю 64-bit версию, она работает на современных Windows.");
        BuildWindows64();
    }

    static void IncludeBlurShadersInGraphicsSettings()
    {
        Shader uiBlur = AssetDatabase.LoadAssetAtPath<Shader>("Assets/Shaders/UI GaussianBlur.shader");
        Shader fullscreenBlur = AssetDatabase.LoadAssetAtPath<Shader>("Assets/Shaders/FullscreenBlur.shader");
        Shader distancePixelation = AssetDatabase.LoadAssetAtPath<Shader>("Assets/Shaders/DistancePixelation.shader");
        if (uiBlur == null || fullscreenBlur == null)
            return;

        SerializedObject graphics = new SerializedObject(
            AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/GraphicsSettings.asset")[0]);
        SerializedProperty alwaysIncluded = graphics.FindProperty("m_AlwaysIncludedShaders");
        AddShaderIfMissing(alwaysIncluded, uiBlur);
        AddShaderIfMissing(alwaysIncluded, fullscreenBlur);
        if (distancePixelation != null)
            AddShaderIfMissing(alwaysIncluded, distancePixelation);
        graphics.ApplyModifiedPropertiesWithoutUndo();
    }

    static void AddShaderIfMissing(SerializedProperty array, Shader shader)
    {
        for (int i = 0; i < array.arraySize; i++)
        {
            if (array.GetArrayElementAtIndex(i).objectReferenceValue == shader)
                return;
        }

        array.InsertArrayElementAtIndex(array.arraySize);
        array.GetArrayElementAtIndex(array.arraySize - 1).objectReferenceValue = shader;
    }
}
