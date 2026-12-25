using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

// Chooses the plugin files that get into a build. Does not change the plugins themselves.
public class PlaygamaBuildFilter : IPreprocessBuildWithReport
{
    // PluginYourGames starts itself in every build and writes to localStorage, which Playgama forbids (requirement 3.2.1).
    // Both files define the same functions, so exactly one of them has to get into a build.
    private const string PLUGIN_YG_STORAGE = "Assets/PluginYourGames/Scripts/Utils/Plugins/LocalStorage.jslib";
    private const string PLAYGAMA_STORAGE = "Assets/Nonogram/Plugins/PlaygamaLocalStorage.jslib";

    // The library has an embedded linker list that keeps its XML and database converters even when nobody uses them.
    // Nothing in the Playgama version uses the library, so its copy without that list is stripped away completely.
    // PluginYourGames needs the original one for saves.
    private const string JSON_LIBRARY = "Packages/com.unity.nuget.newtonsoft-json/Runtime/AOT/Newtonsoft.Json.dll";
    private const string STRIPPABLE_JSON_LIBRARY = "Assets/Nonogram/Plugins/Newtonsoft.Json.dll";

#if PLAYGAMA
    private const bool IS_PLAYGAMA = true;
#else
    private const bool IS_PLAYGAMA = false;
#endif

    public int callbackOrder => 0;

    public void OnPreprocessBuild(BuildReport report)
    {
        SetIncluded(PLUGIN_YG_STORAGE, !IS_PLAYGAMA);
        SetIncluded(PLAYGAMA_STORAGE, IS_PLAYGAMA);
        SetIncluded(JSON_LIBRARY, !IS_PLAYGAMA);
        SetIncluded(STRIPPABLE_JSON_LIBRARY, IS_PLAYGAMA);
    }

    private static void SetIncluded(string path, bool isIncluded)
        => ((PluginImporter)AssetImporter.GetAtPath(path)).SetIncludeInBuildDelegate(_ => isIncluded);
}
