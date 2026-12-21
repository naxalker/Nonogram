using System;
using UnityEngine;

[CreateAssetMenu(fileName = "Color Theme", menuName = "Nonogram/Color Theme")]
public class ColorTheme : ScriptableObject
{
    [Header("Interface")]
    [field: SerializeField] public Color Background { get; private set; }
    [field: SerializeField] public Color Surface { get; private set; }
    [field: SerializeField] public Color SurfaceAlt { get; private set; }
    [field: SerializeField] public Color SurfaceShadow { get; private set; }
    [field: SerializeField] public Color Primary { get; private set; }
    [field: SerializeField] public Color PrimaryDark { get; private set; }
    [field: SerializeField] public Color Text { get; private set; }
    [field: SerializeField] public Color TextSecondary { get; private set; }
    [field: SerializeField] public Color Accent { get; private set; }

    [Header("Grid")]
    [field: SerializeField] public Color ClueBand1 { get; private set; }
    [field: SerializeField] public Color ClueBand2 { get; private set; }
    [field: SerializeField] public Color CellEmpty { get; private set; }
    [field: SerializeField] public Color CellFilled { get; private set; }
    [field: SerializeField] public Color GridLines { get; private set; }
    [field: SerializeField] public Color Cross { get; private set; }

    public Color Get(ThemeColor color) => color switch
    {
        ThemeColor.Background => Background,
        ThemeColor.Surface => Surface,
        ThemeColor.SurfaceAlt => SurfaceAlt,
        ThemeColor.SurfaceShadow => SurfaceShadow,
        ThemeColor.Primary => Primary,
        ThemeColor.PrimaryDark => PrimaryDark,
        ThemeColor.Text => Text,
        ThemeColor.TextSecondary => TextSecondary,
        ThemeColor.Accent => Accent,
        ThemeColor.ClueBand1 => ClueBand1,
        ThemeColor.ClueBand2 => ClueBand2,
        ThemeColor.CellEmpty => CellEmpty,
        ThemeColor.CellFilled => CellFilled,
        ThemeColor.GridLines => GridLines,
        ThemeColor.Cross => Cross,
        _ => throw new ArgumentOutOfRangeException(nameof(color), color, null)
    };
}
