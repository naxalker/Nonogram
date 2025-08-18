using System.IO;
using UnityEditor;
using UnityEngine;

public class LevelSpriteImporter : AssetPostprocessor
{
    private const string LEVELS_SPRITES_PATH = "Assets/Nonogram/Visuals/Level Patterns/";

    void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith(LEVELS_SPRITES_PATH))
        {
            Debug.Log($"Пропускаем импорт текстуры {assetPath} (не в папке {LEVELS_SPRITES_PATH})");
            return;
        }

        var textureImporter = (TextureImporter)assetImporter;

        textureImporter.textureType = TextureImporterType.Sprite;
        textureImporter.spriteImportMode = SpriteImportMode.Multiple;
        textureImporter.spritePixelsPerUnit = 5;
        textureImporter.isReadable = true;
        textureImporter.filterMode = FilterMode.Point;
        textureImporter.textureCompression = TextureImporterCompression.Uncompressed;

        string fileName = Path.GetFileNameWithoutExtension(assetPath);

        textureImporter.GetSourceTextureWidthAndHeight(out int width, out int height);

        if (height % 2 != 0)
        {
            Debug.LogWarning($"Высота текстуры {assetPath} нечетная ({height}px). Нарезка может быть неточной.");
        }

        int sliceHeight = height / 2;

        var spriteSheet = new SpriteMetaData[2];

        spriteSheet[0] = new SpriteMetaData
        {
            name = $"{fileName}_Colored",
            rect = new Rect(0, sliceHeight, width, sliceHeight),
            alignment = (int)SpriteAlignment.Center,
            pivot = new Vector2(0.5f, 0.5f)
        };

        spriteSheet[1] = new SpriteMetaData
        {
            name = $"{fileName}_Outlined",
            rect = new Rect(0, 0, width, sliceHeight),
            alignment = (int)SpriteAlignment.Center,
            pivot = new Vector2(0.5f, 0.5f)
        };

        textureImporter.spritesheet = spriteSheet;
    }
}
