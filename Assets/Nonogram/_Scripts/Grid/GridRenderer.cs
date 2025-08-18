using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zenject;
using System.Collections;
using System;

public class GridRenderer : MonoBehaviour
{
    public event Action<int, int> OnGridRendered;

    [Header("Color Settings")]
    [SerializeField] private Color _clueColor1;
    [SerializeField] private Color _clueColor2;

    [Header("References")]
    [SerializeField] private Cell _cellPrefab;
    [SerializeField] private ClueCell _cluePrefab;
    [SerializeField] private GameObject _separatorPrefab;
    [SerializeField] private Transform _cellsHolder;
    [SerializeField] private Transform _cluesHolder;
    [SerializeField] private Transform _separatorsHolder;
    private float _cellSize;
    private int _maxLeftClueLength;
    private int _maxTopClueLength;

    private Cell[,] _cells;
    private List<List<ClueCell>> _renderedRowClues;
    private List<List<ClueCell>> _renderedColClues;

    private GridManager _gridManager;
    private CluesManager _cluesManager;
    private LevelManager _levelManager;

    [Inject]
    private void Construct(GridManager gridManager, CluesManager cluesManager, LevelManager levelManager)
    {
        _gridManager = gridManager;
        _cluesManager = cluesManager;
        _levelManager = levelManager;
    }

    private void Awake()
    {
        float spriteSize = _cellPrefab.GetComponent<SpriteRenderer>().sprite.bounds.size.x;
        float scale = _cellPrefab.transform.localScale.x;
        _cellSize = spriteSize * scale;

        _gridManager.OnSolutionPatternCreated += SolutionPatternCreatedHandler;
        _cluesManager.OnCluesCreated += CluesCreatedHandler;

        _cluesManager.OnClueCompleted += ClueCompletedHandler;
        _levelManager.OnGameOver += GameOverHandler;
    }

    private void OnDestroy()
    {
        _gridManager.OnSolutionPatternCreated -= SolutionPatternCreatedHandler;
        _cluesManager.OnCluesCreated -= CluesCreatedHandler;
        _cluesManager.OnClueCompleted -= ClueCompletedHandler;
        _levelManager.OnGameOver -= GameOverHandler;
    }

    public Cell GetCell(int y, int x) => _cells[y, x];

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

                    Color cellColor = rowIndex % 2 == 0 ? _clueColor1 : _clueColor2;
                    List<Clue> currentClues = _cluesManager.LeftClues[rowIndex];
                    int clueIndexInList = xRender - (_maxLeftClueLength - currentClues.Count);
                    int? clueValue = null;

                    if (clueIndexInList >= 0 && clueIndexInList < currentClues.Count)
                    {
                        clueValue = currentClues[clueIndexInList].Value;
                        _renderedRowClues[rowIndex].Add(clueCell);
                    }

                    clueCell.SetVisuals(cellColor, clueValue);
                }
                else if (yRender < _maxTopClueLength)
                {
                    int colIndex = xRender - _maxLeftClueLength;

                    ClueCell clueCell = Instantiate(_cluePrefab, _cluesHolder);
                    clueCell.transform.localPosition = new Vector2(xPos, yPos);
                    clueCell.name = $"TopClue_{colIndex}_{yRender}";

                    Color cellColor = colIndex % 2 == 0 ? _clueColor1 : _clueColor2;
                    List<Clue> currentClues = _cluesManager.TopClues[colIndex];
                    int clueIndexInList = yRender - (_maxTopClueLength - currentClues.Count);
                    int? clueValue = null;

                    if (clueIndexInList >= 0 && clueIndexInList < currentClues.Count)
                    {
                        clueValue = currentClues[clueIndexInList].Value;
                        _renderedColClues[colIndex].Add(clueCell);
                    }

                    clueCell.SetVisuals(cellColor, clueValue);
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

                    cell.transform.localPosition = new Vector2(xPos, yPos);
                    cell.name = $"Cell_{cellY}_{cellX}";
                }
            }
        }

        OnGridRendered?.Invoke(rows + _maxTopClueLength, cols + _maxLeftClueLength);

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

    private void GameOverHandler(bool isVictory)
    {
        if (isVictory)
        {
            StartCoroutine(AnimateVictoryReveal());
        }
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
    }
}
