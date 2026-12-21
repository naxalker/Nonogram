using System;
using UnityEngine;
using UnityEngine.Localization;

[Serializable]
public class TutorialStep
{
    [field: SerializeField] public LocalizedString Text { get; private set; }
    [field: SerializeField] public TutorialAction Action { get; private set; }

    // Grid coordinates (x = column, y = row). Fill/Mark steps wait for these cells, Tap steps point at the first one.
    [field: SerializeField] public Vector2Int[] Cells { get; private set; }

    // Tap steps without cells point at this UI element, if set.
    [field: SerializeField] public RectTransform PointerTarget { get; private set; }
}
