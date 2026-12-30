using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditorInternal;
using YG;
using YG.EditorScr;
using YG.Insides;

public static class PlatformSwitcher
{
    private const string PLAYGAMA_DEFINE = "PLAYGAMA";
    private const string PLUGIN_YG_DEFINE = "PLUGIN_YG_2";
    private const string PLAYGAMA_TEMPLATE = "PROJECT:Bridge";

    // InfoYG.SetPlatform excludes the SDKs of all platforms except the selected one from compilation.
    private const string NO_PLUGIN_YOUR_GAMES_PLATFORM = "None";

    public static bool IsActive(PlatformBuildProfile profile)
    {
        bool isAndroid = EditorUserBuildSettings.activeBuildTarget == BuildTarget.Android;

        if (isAndroid || profile.Sdk == PlatformSdk.Android)
            return isAndroid && profile.Sdk == PlatformSdk.Android;

        string[] defines = GetDefines(NamedBuildTarget.WebGL);

        return profile.Sdk switch
        {
            PlatformSdk.Playgama => defines.Contains(PLAYGAMA_DEFINE),
            PlatformSdk.PluginYourGames => defines.Contains(PLUGIN_YG_DEFINE)
                                           && InfoYG.Inst().Basic.platform == profile.PluginYourGamesPlatform,
            _ => false,
        };
    }

    // Right after a switch Unity's asset import worker still runs PluginYourGames with the previous platform
    // and can bring back the asmdef that excludes the selected SDK from compilation.
    public static bool IsSdkExcluded(PlatformBuildProfile profile)
    {
        if (profile.Sdk == PlatformSdk.Playgama)
            return false;

        PlatformSettings platform = profile.PluginYourGamesPlatform;
        string platformFolder = Path.GetDirectoryName(AssetDatabase.GetAssetPath(platform));
        string asmdefPath = $"{platformFolder}/SDK/{platform.nameFull}.asmdef".Replace('\\', '/');

        return File.Exists(asmdefPath) || AssetDatabase.LoadAssetAtPath<AssemblyDefinitionAsset>(asmdefPath) != null;
    }

    public static void Switch(PlatformBuildProfile profile)
    {
        if (profile.Sdk == PlatformSdk.Android)
            SwitchBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
        else
            SwitchBuildTarget(BuildTargetGroup.WebGL, BuildTarget.WebGL);

        if (profile.Sdk == PlatformSdk.Playgama)
            SwitchToPlaygama();
        else
            SwitchToPluginYourGames(profile.PluginYourGamesPlatform);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }

    private static void SwitchToPlaygama()
    {
        DisablePluginYourGames();

        SetDefines(NamedBuildTarget.WebGL,
            GetDefines(NamedBuildTarget.WebGL).Where(d => !IsPluginYourGamesDefine(d)).Append(PLAYGAMA_DEFINE).Distinct());
        PlayerSettings.WebGL.template = PLAYGAMA_TEMPLATE;
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Brotli;
        // Playgama requirement 5.1.1.
        PlayerSettings.WebGL.decompressionFallback = true;
        // The presets of the other platforms change these, and the build becomes larger.
        PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.ExplicitlyThrownExceptionsOnly;
        PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.WebGL, ManagedStrippingLevel.High);
    }

    private static void DisablePluginYourGames()
    {
        InfoYG info = InfoYG.Inst();
        info.Basic.platform = null;
        // PluginYourGames always compiles and re-adds its defines on every project change while autoDefineSymbols is on.
        info.Basic.autoDefineSymbols = false;
        info.Basic.archivingBuild = false;
        SaveInfo(info);

        DefineSymbols.RefreshAutoDefineSubscription();
        InfoYG.SetPlatform(NO_PLUGIN_YOUR_GAMES_PLATFORM);
    }

    private static void SwitchToPluginYourGames(PlatformSettings platform)
    {
        SetDefines(NamedBuildTarget.WebGL, GetDefines(NamedBuildTarget.WebGL).Where(d => d != PLAYGAMA_DEFINE));

        InfoYG info = InfoYG.Inst();
        info.Basic.platform = platform;
        info.Basic.autoDefineSymbols = true;
        // Take these from the platform's preset: some SDKs have to be awaited, some platforms forbid an ad at launch.
        info.platformToggles.syncInitSDK = true;
        info.platformToggles.showFirstAdv = true;
        SaveInfo(info);

        DefineSymbols.RefreshAutoDefineSubscription();
        DefineSymbols.UpdateDefineSymbols();
        platform.ApplyProjectSettings();
        // ApplyProjectSettings changes InfoYG (e.g. archivingBuild) without marking it dirty.
        SaveInfo(info);
    }

    private static void SaveInfo(InfoYG info)
    {
        EditorUtility.SetDirty(info);
        AssetDatabase.SaveAssetIfDirty(info);
    }

    private static bool IsPluginYourGamesDefine(string define)
        => define == PLUGIN_YG_DEFINE
           || define.EndsWith("_yg", StringComparison.Ordinal)
           || define.EndsWith("_YG2", StringComparison.Ordinal);

    private static string[] GetDefines(NamedBuildTarget target)
    {
        PlayerSettings.GetScriptingDefineSymbols(target, out string[] defines);
        return defines;
    }

    private static void SetDefines(NamedBuildTarget target, IEnumerable<string> defines)
        => PlayerSettings.SetScriptingDefineSymbols(target, defines.ToArray());

    private static void SwitchBuildTarget(BuildTargetGroup group, BuildTarget target)
    {
        if (EditorUserBuildSettings.activeBuildTarget != target)
            EditorUserBuildSettings.SwitchActiveBuildTarget(group, target);
    }
}
