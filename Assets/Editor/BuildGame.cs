#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Batchmode entry: Unity.exe -executeMethod BuildGame.PrepareAndBuild
/// </summary>
public static class BuildGame
{
    public const string ScenePath = "Assets/Scenes/Main.unity";
    public const string BuildDir = @"C:\Users\19436\Documents\软风原野-build";
    public const string ExeName = "软风原野.exe";

    public static void PrepareAndBuild()
    {
        try
        {
            PrepareSceneAndSettings();
            DoBuild();
            Debug.Log("BUILD SUCCEEDED: " + Path.Combine(BuildDir, ExeName));
            EditorApplication.Exit(0);
        }
        catch (System.Exception e)
        {
            Debug.LogError("BUILD FAILED: " + e);
            EditorApplication.Exit(1);
        }
    }

    public static void PrepareSceneAndSettings()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
            AssetDatabase.CreateFolder("Assets", "Scenes");

        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        // Make sure a bootstrap exists in the scene (runtime also auto-boots as a fallback).
        var boot = new GameObject("GameBootstrap");
        boot.AddComponent<GameBootstrap>();

        // Tidy the default camera so the game starts in a clear window.
        var cam = Camera.main;
        if (cam != null)
        {
            cam.clearFlags = CameraClearFlags.Skybox;
            cam.fieldOfView = 52f;
            cam.nearClipPlane = 0.08f;
            cam.farClipPlane = 280f;
        }

        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(ScenePath, true)
        };

        PlayerSettings.companyName = "黑厄斯-托克纳斯";
        PlayerSettings.productName = "软风原野";
        PlayerSettings.bundleVersion = "0.2.0";
        PlayerSettings.defaultScreenWidth = 1600;
        PlayerSettings.defaultScreenHeight = 900;
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        PlayerSettings.resizableWindow = true;
        PlayerSettings.defaultIsNativeResolution = false;
        PlayerSettings.runInBackground = true;
        PlayerSettings.visibleInBackground = true;
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Standalone, ScriptingImplementation.Mono2x);
        PlayerSettings.SetApiCompatibilityLevel(BuildTargetGroup.Standalone, ApiCompatibilityLevel.NET_Standard_2_0);
        PlayerSettings.colorSpace = ColorSpace.Gamma;
        PlayerSettings.useMacAppStoreValidation = false;
        PlayerSettings.forceSingleInstance = false;
        PlayerSettings.gpuSkinning = false;
        PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.StandaloneWindows64, true);

        IncludeCustomShaders();

        var named = QualitySettings.names;
        if (named != null && named.Length > 0)
            QualitySettings.SetQualityLevel(named.Length - 1, true);
    }


    static void IncludeCustomShaders()
    {
        string[] paths =
        {
            "Assets/Shaders/Toon.shader",
            "Assets/Shaders/Grass.shader",
            "Assets/Shaders/Ground.shader",
            "Assets/Shaders/Unlit.shader",
            "Assets/Shaders/UnlitTransparent.shader"
        };

        if (!AssetDatabase.IsValidFolder("Assets/Resources"))
            AssetDatabase.CreateFolder("Assets", "Resources");
        foreach (var path in paths)
        {
            var file = System.IO.Path.GetFileName(path);
            var dest = "Assets/Resources/" + file;
            AssetDatabase.CopyAsset(path, dest);
        }
        AssetDatabase.Refresh();

        var assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/GraphicsSettings.asset");
        if (assets == null || assets.Length == 0) return;
        var so = new SerializedObject(assets[0]);
        var prop = so.FindProperty("m_AlwaysIncludedShaders");
        if (prop == null) return;

        var toAdd = new System.Collections.Generic.List<Shader>();
        foreach (var path in paths)
        {
            var s = AssetDatabase.LoadAssetAtPath<Shader>(path);
            if (s != null) toAdd.Add(s);
        }

        for (int i = 0; i < toAdd.Count; i++)
        {
            bool found = false;
            for (int j = 0; j < prop.arraySize; j++)
            {
                if (prop.GetArrayElementAtIndex(j).objectReferenceValue == toAdd[i])
                {
                    found = true;
                    break;
                }
            }
            if (!found)
            {
                prop.arraySize++;
                prop.GetArrayElementAtIndex(prop.arraySize - 1).objectReferenceValue = toAdd[i];
            }
        }
        so.ApplyModifiedProperties();
        AssetDatabase.SaveAssets();
    }

    static void DoBuild()
    {
        if (!Directory.Exists(BuildDir))
            Directory.CreateDirectory(BuildDir);

        string exe = Path.Combine(BuildDir, ExeName);
        var options = new BuildPlayerOptions
        {
            scenes = new[] { ScenePath },
            locationPathName = exe,
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.CompressWithLz4
        };

        var report = BuildPipeline.BuildPlayer(options);
        if (report == null)
            throw new System.Exception("BuildPipeline.BuildPlayer returned null.");

        var summary = report.summary;
        Debug.Log("Build result=" + summary.result + " size=" + summary.totalSize + " errors=" + summary.totalErrors + " path=" + summary.outputPath);
        if (summary.result != BuildResult.Succeeded)
            throw new System.Exception("BuildPipeline result: " + summary.result + " errors=" + summary.totalErrors);
    }
}
#endif
