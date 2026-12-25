using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Zenject;

public class GridManager : IInitializable, IDisposable
{
    public event Action<bool[,]> OnSolutionPatternCreated;
    public event Action<int, int> OnCellRevealed;
    public event Action OnPlayerPatternChanged;
    public event Action OnWrongInteraction;
    public event Action<bool, int> OnLineCompleted; // isRow, lineIndex
    public event Action OnCompleted;

    private bool[,] _solutionPattern;
    private CellType[,] _playerPattern;

    private bool _isSolutionPatternCreated;
    private int _totalFilledCells;
    private int _playerFilledCells;
    private Cell _currentActiveCell;

    [Inject] private readonly InteractionHandler _interactionHandler;
    private readonly GridRenderer _gridRenderer;

    public GridManager(GridRenderer gridRenderer)
    {
        _gridRenderer = gridRenderer;
    }

    public bool[,] SolutionPattern => _solutionPattern;
    public CellType[,] PlayerPattern => _playerPattern;
    public bool IsSolutionPatternCreated => _isSolutionPatternCreated;
    public float LevelProgress => (float)_playerFilledCells / _totalFilledCells;

    public void Initialize()
    {
        _interactionHandler.OnCellInteracted += CellInteractedHandler;
        _interactionHandler.OnCellHovered += CellHoveredHandler;
    }

    public void Dispose()
    {
        _interactionHandler.OnCellInteracted -= CellInteractedHandler;
        _interactionHandler.OnCellHovered -= CellHoveredHandler;
    }

    public void GeneratePattern(Sprite sprite)
    {
        if (sprite == null)
        {
            Debug.LogError("Sprite is null!");
            return;
        }

        Texture2D sourceTexture = sprite.texture;
        Rect spriteRect = sprite.rect;

        Texture2D croppedTexture =
            new Texture2D(
                (int)spriteRect.width,
                (int)spriteRect.height
            );

        Color[] pixels = sourceTexture.GetPixels(
            (int)spriteRect.x,
            (int)spriteRect.y,
            (int)spriteRect.width,
            (int)spriteRect.height
        );

        croppedTexture.SetPixels(pixels);
        croppedTexture.Apply();

        GenerateSolutionPattern(croppedTexture);

        _playerPattern =
            new CellType[
                _solutionPattern.GetLength(0),
                _solutionPattern.GetLength(1)
            ];

#if UNITY_EDITOR
        Debug.Log($"Solution Pattern from sprite {sprite.name}:");
        string row = "";
        for (int y = 0; y < _solutionPattern.GetLength(0); y++)
        {
            for (int x = 0; x < _solutionPattern.GetLength(1); x++)
            {
                row += _solutionPattern[y, x] ? "■ " : "□ ";
            }
            row += '\n';
        }
        Debug.Log(row);
#endif
    }

    public void SetPlayerPattern(CellType[,] playerPattern)
    {
        if (playerPattern == null ||
            playerPattern.GetLength(0) != _solutionPattern.GetLength(0) ||
            playerPattern.GetLength(1) != _solutionPattern.GetLength(1))
        {
            Debug.LogError("Invalid player pattern provided!");
            return;
        }

        _playerPattern = playerPattern;

        for (int y = 0; y < _playerPattern.GetLength(0); y++)
        {
            for (int x = 0; x < _playerPattern.GetLength(1); x++)
            {
                if (_playerPattern[y, x] != CellType.Empty)
                {
                    RevealCell(
                        y,
                        x,
                        checkForCompletion: false,
                        revealImmediately: true,
                        withSound: false);
                }
            }
        }
    }

    public async void RevealRandomCells(int count)
    {
        if (count >= _totalFilledCells - _playerFilledCells)
        {
            count = _totalFilledCells - _playerFilledCells;
        }

        int revealedCount = 0;
        System.Random random = new System.Random();

        while (revealedCount < count)
        {
            int y = random.Next(_solutionPattern.GetLength(0));
            int x = random.Next(_solutionPattern.GetLength(1));

            if (_solutionPattern[y, x] && _playerPattern[y, x] == CellType.Empty)
            {
                RevealCell(y, x);

                revealedCount++;

                await UniTask.Delay(100);
            }
        }
    }

    private void GenerateSolutionPattern(Texture2D solutionTexture)
    {
        int width = solutionTexture.width;
        int height = solutionTexture.height;

        _solutionPattern = new bool[height, width];

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                Color pixelColor = solutionTexture.GetPixel(x, y);

                if (pixelColor.a == 0f)
                {
                    _solutionPattern[height - 1 - y, x] = false;
                }
                else
                {
                    _solutionPattern[height - 1 - y, x] = true;

                    _totalFilledCells++;
                }
            }
        }

        _isSolutionPatternCreated = true;

        OnSolutionPatternCreated?.Invoke(_solutionPattern);
    }

    private void CellInteractedHandler(Cell cell, InteractionType interactionType)
    {
        if (interactionType == InteractionType.Fill && _solutionPattern[cell.Y, cell.X] == false ||
            interactionType == InteractionType.Mark && _solutionPattern[cell.Y, cell.X] == true)
        {
            OnWrongInteraction?.Invoke();

            _interactionHandler.ResetInteraction();

            RevealCell(cell.Y, cell.X, isCorrect: false);
        }
        else
        {
            RevealCell(cell.Y, cell.X, isCorrect: true);
        }
    }

    private void CellHoveredHandler(Cell cell)
    {
        if (_currentActiveCell != cell)
        {
            if (_currentActiveCell != null)
            {
                _currentActiveCell.HighlightCell();
            }

            _currentActiveCell = cell;

            _gridRenderer.HighlightCells(cell.Y, cell.X);
        }
    }

    private void RevealCell(
        int y,
        int x,
        bool checkForCompletion = true,
        bool revealImmediately = false,
        bool isCorrect = true,
        bool withSound = true)
    {
        Cell cell = _gridRenderer.GetCell(y, x);

        if (cell.Reveal(revealImmediately, isCorrect, withSound))
        {
            _playerPattern[cell.Y, cell.X] = cell.CellType;
            OnPlayerPatternChanged?.Invoke();

            if (cell.CellType == CellType.Filled)
            {
                _playerFilledCells++;

                if (checkForCompletion)
                {
                    CheckForLineCompletion(false, cell.X);
                    CheckForLineCompletion(true, cell.Y);
                }

                OnCellRevealed?.Invoke(cell.Y, cell.X);

                CheckForGameCompletion();
            }
        }
    }

    private void CheckForLineCompletion(
        bool isRow,
        int lineIndex)
    {
        int height = _playerPattern.GetLength(0);
        int width = _playerPattern.GetLength(1);

        bool isLineComplete = true;

        if (isRow)
        {
            for (int x = 0; x < width; x++)
            {
                if (_solutionPattern[lineIndex, x] != _playerPattern[lineIndex, x].ToBool())
                {
                    isLineComplete = false;
                    break;
                }
            }

            if (isLineComplete)
            {
                for (int x = 0; x < width; x++)
                {
                    RevealCell(
                        lineIndex,
                        x,
                        checkForCompletion: true,
                        revealImmediately: false,
                        isCorrect: true,
                        withSound: false
                    );
                }

                OnLineCompleted?.Invoke(true, lineIndex);
            }
        }
        else
        {
            for (int y = 0; y < height; y++)
            {
                if (_solutionPattern[y, lineIndex] != _playerPattern[y, lineIndex].ToBool())
                {
                    isLineComplete = false;
                    break;
                }
            }

            if (isLineComplete)
            {
                for (int y = 0; y < height; y++)
                {
                    RevealCell(
                        y,
                        lineIndex,
                        checkForCompletion: true,
                        revealImmediately: false,
                        isCorrect: true,
                        withSound: false
                    );
                }

                OnLineCompleted?.Invoke(false, lineIndex);
            }
        }
    }

    private void CheckForGameCompletion()
    {
        bool isComplete = true;
        for (int y = 0; y < _solutionPattern.GetLength(0); y++)
        {
            for (int x = 0; x < _solutionPattern.GetLength(1); x++)
            {
                if (_solutionPattern[y, x] != _playerPattern[y, x].ToBool())
                {
                    isComplete = false;
                    break;
                }
            }
            if (!isComplete) break;
        }

        if (isComplete)
        {
            OnCompleted?.Invoke();
        }
    }

    public void CheckForCompletedRows()
    {
        int height = _playerPattern.GetLength(0);
        int width = _playerPattern.GetLength(1);

        // Проверяем строки
        for (int y = 0; y < height; y++)
        {
            bool allEmpty = true;
            bool allFilled = true;
            for (int x = 0; x < width; x++)
            {
                if (_solutionPattern[y, x]) allEmpty = false;
                else allFilled = false;
            }
            if (allEmpty || allFilled)
            {
                for (int x = 0; x < width; x++)
                {
                    _playerPattern[y, x] = allFilled ? CellType.Filled : CellType.Empty;

                    RevealCell(y, x, true);
                }
            }
        }

        // Проверяем столбцы
        for (int x = 0; x < width; x++)
        {
            bool allEmpty = true;
            bool allFilled = true;
            for (int y = 0; y < height; y++)
            {
                if (_solutionPattern[y, x]) allEmpty = false;
                else allFilled = false;
            }
            if (allEmpty || allFilled)
            {
                for (int y = 0; y < height; y++)
                {
                    _playerPattern[y, x] = allFilled ? CellType.Filled : CellType.Empty;

                    RevealCell(y, x, true);
                }
            }
        }
    }
}
