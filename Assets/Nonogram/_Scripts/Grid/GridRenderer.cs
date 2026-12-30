using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zenject;
using System.Collections;
using System;
using DG.Tweening;

public class GridRenderer : MonoBehaviour
{
    public event Action<Bounds> OnGridRendered;

    private const float APPEAR_TOTAL_DELAY = 0.4f;
    private const float LINE_WAVE_DELAY = 0.15f;
    private const float LINE_WAVE_STEP = 0.03f;
    // Semitones of a major pentatonic scale, any sequence of them sounds pleasant.
    private static readonly int[] LINE_COMBO_SEMITONES = { 0, 2, 4, 7, 9, 12 };
    private const float LINE_COMBO_RESET_TIME = 1.5f;
    private const float VICTORY_FADE_DURATION = 0.5f;
    private const float VICTORY_FRAME_PADDING = 0.45f;
    private const float VICTORY_FRAME_SCALE = 0.8f;

    [Header("References")]
    [SerializeField] private Cell _cellPrefab;
    [SerializeField] private ClueCell _cluePrefab;
    [SerializeField] private GameObject _separatorPrefab;
    [SerializeField] private Transform _cellsHolder;
    [SerializeField] private Transform _cluesHolder;
    [SerializeField] private Transform _separatorsHolder;

    [Header("Line Completed")]
    [SerializeField] private AudioSource _lineCompletedAudioSource;

    [Header("Victory")]
    [SerializeField] private SpriteRenderer _victoryFrame;
    [SerializeField] private SpriteRenderer _victoryPicture;

    private float _cellSize;
    private int _maxLeftClueLength;
    private int _maxTopClueLength;

    private Cell[,] _cells;
    private List<List<ClueCell>> _renderedRowClues;
    private List<List<ClueCell>> _renderedColClues;

    private GridManager _gridManager;
    private CluesManager _cluesManager;
    private LevelManager _levelManager;
    private ColorTheme _theme;

    private float _appearStep;
    private int _lineCombo;
    private float _lastLineCompletedTime = float.NegativeInfinity;

    [Inject]
    private void Construct(GridManager gridManager, CluesManager cluesManager, LevelManager levelManager, ThemeManager themeManager)
    {
        _gridManager = gridManager;
        _cluesManager = cluesManager;
        _levelManager = levelManager;
        _theme = themeManager.Theme;
    }

    private void Awake()
    {
        float spriteSize = _cellPrefab.GetComponent<SpriteRenderer>().sprite.bounds.size.x;
        float scale = _cellPrefab.transform.localScale.x;
        _cellSize = spriteSize * scale;

        _gridManager.OnSolutionPatternCreated += SolutionPatternCreatedHandler;
        _cluesManager.OnCluesCreated += CluesCreatedHandler;

        _cluesManager.OnClueCompleted += ClueCompletedHandler;
        _gridManager.OnLineCompleted += LineCompletedHandler;
        _levelManager.OnGameOver += GameOverHandler;
    }

    private void OnDestroy()
    {
        _gridManager.OnSolutionPatternCreated -= SolutionPatternCreatedHandler;
        _cluesManager.OnCluesCreated -= CluesCreatedHandler;
        _cluesManager.OnClueCompleted -= ClueCompletedHandler;
        _gridManager.OnLineCompleted -= LineCompletedHandler;
        _levelManager.OnGameOver -= GameOverHandler;
    }

    public Cell GetCell(int y, int x) => _cells[y, x];

    // The picture with its frame.
    public Bounds VictoryBounds => new(CellsCenter, _victoryFrame.size);

    private Vector3 CellsCenter =>
        (_cells[0, 0].transform.position + _cells[_cells.GetLength(0) - 1, _cells.GetLength(1) - 1].transform.position) / 2f;

    public void HighlightCells(int y, int x)
    {
        for (int i = 0; i < _cells.GetLength(0); i++)
        {
            for (int j = 0; j < _cells.GetLength(1); j++)
            {
                if (i == y || j == x)
                {
                    _cells[i, j].HighlightCell();
                }
                else
                {
                    _cells[i, j].ResetHighlight();
                }
            }
        }

        for (int i = 0; i < _renderedRowClues.Count; i++)
        {
            foreach (ClueCell clueCell in _renderedRowClues[i])
            {
                if (i == y)
                {
                    clueCell.HighlightCell();
                }
                else
                {
                    clueCell.ResetHighlight();
                }
            }
        }

        for (int i = 0; i < _renderedColClues.Count; i++)
        {
            foreach (ClueCell clueCell in _renderedColClues[i])
            {
                if (i == x)
                {
                    clueCell.HighlightCell();
                }
                else
                {
                    clueCell.ResetHighlight();
                }
            }
        }
    }

    private void SolutionPatternCreatedHandler(bool[,] solutionPattern)
    {
        if (_cluesManager.AreCluesCreated)
            RenderGrid();
    }

    private void CluesCreatedHandler(List<List<Clue>> leftClues, List<List<Clue>> topClues)
    {
        if (_gridManager.IsSolutionPatternCreated)
            RenderGrid();
    }

    private void RenderGrid()
    {
        _renderedRowClues = new List<List<ClueCell>>();
        for (int i = 0; i < _cluesManager.LeftClues.Count; i++) _renderedRowClues.Add(new List<ClueCell>());

        _renderedColClues = new List<List<ClueCell>>();
        for (int i = 0; i < _cluesManager.TopClues.Count; i++) _renderedColClues.Add(new List<ClueCell>());

        _maxLeftClueLength = _cluesManager.LeftClues.Max(clueList => clueList.Count);
        _maxTopClueLength = _cluesManager.TopClues.Max(clueList => clueList.Count);

        int rows = _gridManager.SolutionPattern.GetLength(0);
        int cols = _gridManager.SolutionPattern.GetLength(1);

        _cells = new Cell[rows, cols];
        // Cells and clues pop in as a diagonal wave from the top-left corner.
        _appearStep = APPEAR_TOTAL_DELAY / (rows + cols);
        float gridWidth = (cols + _maxLeftClueLength) * _cellSize;
        float gridHeight = (rows + _maxTopClueLength) * _cellSize;

        float startX = -(gridWidth / 2) + (_cellSize / 2);
        float startY = (gridHeight / 2) - (_cellSize / 2);

        for (int yRender = 0; yRender < rows + _maxTopClueLength; yRender++)
        {
            for (int xRender = 0; xRender < cols + _maxLeftClueLength; xRender++)
            {
                float xPos = startX + xRender * _cellSize;
                float yPos = startY - yRender * _cellSize;

                if (xRender < _maxLeftClueLength && yRender < _maxTopClueLength)
                {
                    continue;
                }
                else if (xRender < _maxLeftClueLength)
                {
                    int rowIndex = yRender - _maxTopClueLength;

                    ClueCell clueCell = Instantiate(_cluePrefab, _cluesHolder);
                    clueCell.transform.localPosition = new Vector2(xPos, yPos);
                    clueCell.name = $"LeftClue_{rowIndex}_{xRender}";

                    Color cellColor = rowIndex % 2 == 0 ? _theme.ClueBand1 : _theme.ClueBand2;
                    List<Clue> currentClues = _cluesManager.LeftClues[rowIndex];
                    int clueIndexInList = xRender - (_maxLeftClueLength - currentClues.Count);
                    int? clueValue = null;

                    if (clueIndexInList >= 0 && clueIndexInList < currentClues.Count)
                    {
                        clueValue = currentClues[clueIndexInList].Value;
                        _renderedRowClues[rowIndex].Add(clueCell);
                    }

                    clueCell.SetVisuals(cellColor, _theme.Text, clueValue);
                    clueCell.AnimateAppear(rowIndex * _appearStep);
                }
                else if (yRender < _maxTopClueLength)
                {
                    int colIndex = xRender - _maxLeftClueLength;

                    ClueCell clueCell = Instantiate(_cluePrefab, _cluesHolder);
                    clueCell.transform.localPosition = new Vector2(xPos, yPos);
                    clueCell.name = $"TopClue_{colIndex}_{yRender}";

                    Color cellColor = colIndex % 2 == 0 ? _theme.ClueBand1 : _theme.ClueBand2;
                    List<Clue> currentClues = _cluesManager.TopClues[colIndex];
                    int clueIndexInList = yRender - (_maxTopClueLength - currentClues.Count);
                    int? clueValue = null;

                    if (clueIndexInList >= 0 && clueIndexInList < currentClues.Count)
                    {
                        clueValue = currentClues[clueIndexInList].Value;
                        _renderedColClues[colIndex].Add(clueCell);
                    }

                    clueCell.SetVisuals(cellColor, _theme.Text, clueValue);
                    clueCell.AnimateAppear(colIndex * _appearStep);
                }
                else
                {
                    Cell cell = Instantiate(_cellPrefab, _cellsHolder);
                    _cells[yRender - _maxTopClueLength, xRender - _maxLeftClueLength] = cell;

                    int cellY = yRender - _maxTopClueLength;
                    int cellX = xRender - _maxLeftClueLength;
                    cell.Setup(
                        cellY,
                        cellX,
                        _gridManager.SolutionPattern[cellY, cellX] ? CellType.Filled : CellType.Empty,
                        GetColorFromSprite(_levelManager.ColoredSprite, cellX, cellY)
                    );
                    cell.ApplyTheme(_theme);

                    cell.transform.localPosition = new Vector2(xPos, yPos);
                    cell.name = $"Cell_{cellY}_{cellX}";
                    cell.AnimateAppear((cellX + cellY) * _appearStep);
                }
            }
        }

        _victoryFrame.size = new Vector2(
            cols * _cellSize + VICTORY_FRAME_PADDING * 2f,
            rows * _cellSize + VICTORY_FRAME_PADDING * 2f);

        OnGridRendered?.Invoke(new Bounds(_cellsHolder.position, new Vector2(gridWidth, gridHeight)));

        CreateSeparators(rows, cols, startX, startY);
    }

    private void CreateSeparators(int rows, int cols, float startX, float startY)
    {
        float thickness = _cellSize * 0.15f;
        float gridStartX = startX + _maxLeftClueLength * _cellSize;
        float gridStartY = startY - _maxTopClueLength * _cellSize;

        // Вертикальные разделители
        for (int x = 0; ; x += 5)
        {
            if (x > cols) x = cols;

            float xPos = gridStartX + (x - 0.5f) * _cellSize;
            GameObject sep = Instantiate(_separatorPrefab, _separatorsHolder);
            sep.GetComponent<SpriteRenderer>().color = _theme.GridLines;
            sep.transform.localPosition = new Vector2(xPos, gridStartY + (1 - rows) * _cellSize * 0.5f);
            sep.transform.localScale = new Vector3(thickness, rows * _cellSize + thickness, 1f);

            if (x == cols) break;
        }

        // Горизонтальные разделители
        for (int y = 0; ; y += 5)
        {
            if (y > rows) y = rows;

            float yPos = gridStartY - (y - 0.5f) * _cellSize;
            GameObject sep = Instantiate(_separatorPrefab, _separatorsHolder);
            sep.GetComponent<SpriteRenderer>().color = _theme.GridLines;
            sep.transform.localPosition = new Vector2(gridStartX + (cols - 1) * _cellSize * 0.5f, yPos);
            sep.transform.localScale = new Vector3(cols * _cellSize + thickness, thickness, 1f);

            if (y == rows) break;
        }
    }

    private void ClueCompletedHandler(bool isRow, int lineIndex, int clueIndex)
    {
        if (isRow)
        {
            _renderedRowClues[lineIndex][clueIndex].SetCompleted();
        }
        else
        {
            _renderedColClues[lineIndex][clueIndex].SetCompleted();
        }
    }

    private void LineCompletedHandler(bool isRow, int lineIndex)
    {
        int length = isRow ? _cells.GetLength(1) : _cells.GetLength(0);

        for (int i = 0; i < length; i++)
        {
            Cell cell = isRow ? _cells[lineIndex, i] : _cells[i, lineIndex];
            cell.AnimateLineCompleted(LINE_WAVE_DELAY + i * LINE_WAVE_STEP);
        }

        foreach (ClueCell clueCell in isRow ? _renderedRowClues[lineIndex] : _renderedColClues[lineIndex])
        {
            clueCell.AnimateLineCompleted(LINE_WAVE_DELAY);
        }

        // Lines solved in quick succession sound higher and higher.
        _lineCombo = Time.time - _lastLineCompletedTime < LINE_COMBO_RESET_TIME
            ? Mathf.Min(_lineCombo + 1, LINE_COMBO_SEMITONES.Length - 1)
            : 0;
        _lastLineCompletedTime = Time.time;

        _lineCompletedAudioSource.pitch = Mathf.Pow(2f, LINE_COMBO_SEMITONES[_lineCombo] / 12f);
        _lineCompletedAudioSource.Play();
    }

    private void GameOverHandler(bool isVictory)
    {
        if (isVictory)
        {
            FadeOutCluesAndSeparators();
            ShowVictoryFrame();
            StartCoroutine(AnimateVictoryReveal());
        }
    }

    // Leaves only the picture on screen.
    private void FadeOutCluesAndSeparators()
    {
        foreach (ClueCell clueCell in _cluesHolder.GetComponentsInChildren<ClueCell>())
        {
            clueCell.FadeOut(VICTORY_FADE_DURATION);
        }

        foreach (SpriteRenderer separator in _separatorsHolder.GetComponentsInChildren<SpriteRenderer>())
        {
            separator.DOFade(0f, VICTORY_FADE_DURATION);
        }
    }

    private void ShowVictoryFrame()
    {
        _victoryFrame.gameObject.SetActive(true);
        _victoryFrame.transform.position = CellsCenter;
        _victoryFrame.color = _theme.Primary;
        _victoryFrame.DOFade(1f, VICTORY_FADE_DURATION).From(0f);
        _victoryFrame.transform.DOScale(1f, VICTORY_FADE_DURATION)
            .From(VICTORY_FRAME_SCALE)
            .SetEase(Ease.OutBack);
    }

    // One texture over the cells, so no gaps between them are visible at any scale.
    private void ShowVictoryPicture()
    {
        int rows = _cells.GetLength(0);
        int cols = _cells.GetLength(1);

        var texture = new Texture2D(cols, rows, TextureFormat.RGBA32, false)
        {
            filterMode = FilterMode.Point,
            wrapMode = TextureWrapMode.Clamp
        };

        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < cols; x++)
            {
                texture.SetPixel(x, rows - 1 - y, GetColorFromSprite(_levelManager.ColoredSprite, x, y));
            }
        }

        texture.Apply();

        _victoryPicture.gameObject.SetActive(true);
        _victoryPicture.transform.position = CellsCenter;
        _victoryPicture.sprite = Sprite.Create(
            texture, new Rect(0, 0, cols, rows), Vector2.one * 0.5f, 1f / _cellSize);
        _victoryPicture.DOFade(1f, VICTORY_FADE_DURATION).From(0f);
    }

    private Color GetColorFromSprite(Sprite sprite, int x, int y)
    {
        Texture2D texture = sprite.texture;
        Rect spriteRect = sprite.rect;

        int textureX = (int)spriteRect.x + x;
        int textureY = (int)spriteRect.y + (int)spriteRect.height - 1 - y;

        Color pixelColor = texture.GetPixel(textureX, textureY);

        if (pixelColor.a < 0.1f)
        {
            return Color.white;
        }

        return pixelColor;
    }

    private IEnumerator AnimateVictoryReveal()
    {
        int rows = _cells.GetLength(0);
        int cols = _cells.GetLength(1);

        float cellDelay = 0.05f;

        // Анимируем по диагонали от левого верхнего угла
        for (int diagonal = 0; diagonal < rows + cols - 1; diagonal++)
        {
            // Для каждой диагонали анимируем все ячейки одновременно
            for (int row = 0; row < rows; row++)
            {
                int col = diagonal - row;
                if (col >= 0 && col < cols)
                {
                    Cell cell = _cells[row, col];
                    if (cell != null)
                    {
                        cell.AnimateVictoryReveal();
                    }
                }
            }

            yield return new WaitForSeconds(cellDelay);
        }

        yield return new WaitForSeconds(Cell.VICTORY_DURATION);

        ShowVictoryPicture();
    }
}
