using UnityEngine;
using UnityEngine.Localization;

#if UNITY_EDITOR
using NaughtyAttributes;
using UnityEditor.Localization;
using UnityEditor;
using System.IO;
using System.Linq;
#endif

public enum LevelDifficulty
{
    Easy,
    Medium,
    Hard
}

[CreateAssetMenu(fileName = "Level", menuName = "Configs/LevelConfig")]
public class LevelConfig : ScriptableObject
{
    [field: SerializeField] public int LevelId { get; private set; }
    [field: SerializeField] public LocalizedString Name { get; private set; }
    [field: SerializeField] public LevelDifficulty LevelDifficulty { get; private set; }
    [field: SerializeField] public Sprite OutlineSprite { get; private set; }
    [field: SerializeField] public Sprite ColoredSprite { get; private set; }

#if UNITY_EDITOR
    [Button("Generate Level ID")]
    private void GenerateLevelId()
    {
        string assetPath = AssetDatabase.GetAssetPath(this);
        if (string.IsNullOrEmpty(assetPath)) return;

        // Определяем сложность по папке
        LevelDifficulty difficulty = GetDifficultyFromPath(assetPath);

        LevelDifficulty = difficulty;

        // Получаем количество файлов в папке
        string folderPath = Path.GetDirectoryName(assetPath);
        string[] levelFiles = Directory.GetFiles(folderPath, "*.asset");
        int levelCount = levelFiles.Length;

        // Генерируем ID по формуле
        int baseId = levelCount;
        int finalId = difficulty switch
        {
            LevelDifficulty.Easy => baseId,
            LevelDifficulty.Medium => 1000 + baseId,
            LevelDifficulty.Hard => 2000 + baseId,
            _ => baseId
        };

        LevelId = finalId;

        string newFileName = $"Level_{finalId}.asset";
        AssetDatabase.RenameAsset(assetPath, newFileName);

        EditorUtility.SetDirty(this);
    }

    [Button("Setup Level Config")]
    private void SetupLevelConfig()
    {
        // Создаем локализованную строку
        string tableName = LevelDifficulty switch
        {
            LevelDifficulty.Easy => "EasyLevels",
            LevelDifficulty.Medium => "MediumLevels",
            LevelDifficulty.Hard => "HardLevels",
            _ => "EasyLevels"
        };

        var stringTableCollection =
            LocalizationEditorSettings.GetStringTableCollection(tableName);

        var sharedTableData = stringTableCollection.SharedData;
        int targetIndex =
            Mathf.Clamp((LevelId - 1) % 1000, 0, sharedTableData.Entries.Count - 1);
        var sharedEntry = sharedTableData.Entries.ElementAt(targetIndex);
        string entryKey = sharedEntry.Key;

        Name = new LocalizedString(tableName, entryKey);

        // Загружаем спрайты
        string spriteFolderPath =
            $"Assets/Nonogram/Visuals/Level Patterns/{LevelDifficulty}";
        string[] spriteFiles = Directory.GetFiles(spriteFolderPath, "*.png");

        string targetSpriteFile =
            spriteFiles.FirstOrDefault(
                f =>
                Path.GetFileName(f).StartsWith($"{LevelId}_")
            );

        if (!string.IsNullOrEmpty(targetSpriteFile))
        {
            Sprite[] sprites =
                AssetDatabase.LoadAllAssetsAtPath(targetSpriteFile)
                             .OfType<Sprite>()
                             .ToArray();

            if (sprites.Length >= 2)
            {
                ColoredSprite = sprites[0];
                OutlineSprite = sprites[1];
            }
        }

        EditorUtility.SetDirty(this);
    }

    private LevelDifficulty GetDifficultyFromPath(string assetPath)
    {
        if (assetPath.Contains("/Easy/")) return LevelDifficulty.Easy;
        if (assetPath.Contains("/Medium/")) return LevelDifficulty.Medium;
        if (assetPath.Contains("/Hard/")) return LevelDifficulty.Hard;
        return LevelDifficulty.Easy;
    }
#endif
}
