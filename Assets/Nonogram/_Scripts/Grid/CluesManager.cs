using System;
using System.Collections.Generic;
using System.Linq;
using Zenject;

public class Clue
{
    public int Value;
    public bool IsCompleted;

    public Clue(int value)
    {
        Value = value;
        IsCompleted = false;
    }
}

public class CluesManager : IInitializable, IDisposable
{
    public event Action<List<List<Clue>>, List<List<Clue>>> OnCluesCreated;
    public event Action<bool, int, int> OnClueCompleted; // isRow, lineIndex, clueIndex

    private List<List<Clue>> _leftClues = new List<List<Clue>>();
    private List<List<Clue>> _topClues = new List<List<Clue>>();
    private bool _areCluesCreated;

    [Inject] private readonly GridManager _gridManager;

    public List<List<Clue>> LeftClues => _leftClues;
    public List<List<Clue>> TopClues => _topClues;
    public bool AreCluesCreated => _areCluesCreated;

    public void Initialize()
    {
        _gridManager.OnSolutionPatternCreated += SolutionPatternCreatedHandler;
        _gridManager.OnCellRevealed += CellRevealedHandler;
    }

    public void Dispose()
    {
        _gridManager.OnSolutionPatternCreated -= SolutionPatternCreatedHandler;
        _gridManager.OnCellRevealed -= CellRevealedHandler;
    }

    private void SolutionPatternCreatedHandler(bool[,] solutionPattern)
    {
        GenerateClues(solutionPattern);
        _areCluesCreated = true;

        OnCluesCreated?.Invoke(_leftClues, _topClues);
    }

    private void CellRevealedHandler(int y, int x)
    {
        if (!_areCluesCreated) return;

        CheckClues(true, y);

        CheckClues(false, x);
    }

    private void GenerateClues(bool[,] solutionPattern)
    {
        _leftClues.Clear();
        _topClues.Clear();

        int rows = solutionPattern.GetLength(0);
        int cols = solutionPattern.GetLength(1);

        for (int y = 0; y < rows; y++)
        {
            _leftClues.Add(GenerateCluesForLine(solutionPattern, y, cols, true));
        }

        for (int x = 0; x < cols; x++)
        {
            _topClues.Add(GenerateCluesForLine(solutionPattern, x, rows, false));
        }
    }

    private List<Clue> GenerateCluesForLine(bool[,] pattern, int lineIndex, int lineLength, bool isRow)
    {
        List<Clue> clues = new List<Clue>();
        int count = 0;

        for (int i = 0; i < lineLength; i++)
        {
            bool cellValue = isRow ? pattern[lineIndex, i] : pattern[i, lineIndex];
            if (cellValue)
            {
                count++;
            }
            else
            {
                if (count > 0)
                {
                    clues.Add(new Clue(count));
                    count = 0;
                }
            }
        }

        if (count > 0)
        {
            clues.Add(new Clue(count));
        }

        if (clues.Count == 0)
        {
            clues.Add(new Clue(0));
        }

        return clues;
    }

    private void CheckClues(bool isRow, int lineIndex)
    {
        List<Clue> clues = isRow ? _leftClues[lineIndex] : _topClues[lineIndex];

        var solutionSegments = GetSegments(_gridManager.SolutionPattern, lineIndex, isRow);
        var playerSegments = GetSegments(_gridManager.PlayerPattern.ToBoolArray(), lineIndex, isRow);

        if (solutionSegments.Count == 0 && playerSegments.Count == 0)
        {
            for (int i = 0; i < clues.Count; i++)
            {
                if (!clues[i].IsCompleted)
                {
                    clues[i].IsCompleted = true;
                    OnClueCompleted?.Invoke(isRow, lineIndex, i);
                }
            }
            return;
        }

        for (int i = 0; i < Math.Min(clues.Count, solutionSegments.Count); i++)
        {
            if (clues[i].IsCompleted) continue;

            var solution = solutionSegments[i];
            bool isComplete = playerSegments.Any(p => p.start == solution.start && p.length == solution.length);

            if (isComplete)
            {
                clues[i].IsCompleted = true;
                OnClueCompleted?.Invoke(isRow, lineIndex, i);
            }
        }
    }

    private List<(int start, int length)> GetSegments(bool[,] pattern, int lineIndex, bool isRow)
    {
        var segments = new List<(int start, int length)>();
        int lineLength = isRow ? pattern.GetLength(1) : pattern.GetLength(0);
        int start = -1;

        for (int i = 0; i < lineLength; i++)
        {
            bool filled = isRow ? pattern[lineIndex, i] : pattern[i, lineIndex];

            if (filled && start == -1)
            {
                start = i;
            }
            else if (!filled && start != -1)
            {
                segments.Add((start, i - start));
                start = -1;
            }
        }

        if (start != -1)
            segments.Add((start, lineLength - start));

        return segments;
    }
}
