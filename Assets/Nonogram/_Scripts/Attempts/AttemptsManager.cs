using System;
using Zenject;

public class AttemptsManager : IInitializable, IDisposable
{
    public event Action<int, int> OnAttemptsCountChanged; // current attempts, previous attempts
    public event Action<int> OnAttemptsSet;

    public const int MAX_ATTEMPTS = 3;

    private int _attemptsCount = MAX_ATTEMPTS;

    private readonly GridManager _gridManager;
    private readonly SignalBus _signalBus;

    public AttemptsManager(GridManager gridManager, SignalBus signalBus)
    {
        _gridManager = gridManager;
        _signalBus = signalBus;
    }

    public int AttemptsCount => _attemptsCount;

    public void Initialize()
    {
        _gridManager.OnWrongInteraction += WrongInteractionHandler;
    }

    public void Dispose()
    {
        _gridManager.OnWrongInteraction -= WrongInteractionHandler;
    }

    public void SetAttempts(int attempts)
    {
        if (attempts < 0 || attempts > MAX_ATTEMPTS)
        {
            throw new ArgumentOutOfRangeException(nameof(attempts), $"Attempts must be between 0 and {MAX_ATTEMPTS}.");
        }

        _attemptsCount = attempts;

        OnAttemptsSet?.Invoke(_attemptsCount);
    }

    public void AddExtraAttempt()
    {
        _attemptsCount++;

        OnAttemptsCountChanged?.Invoke(_attemptsCount, _attemptsCount - 1);
    }

    private void WrongInteractionHandler()
    {
        _attemptsCount--;

        _signalBus.Fire<AttemptSpentSignal>();
        OnAttemptsCountChanged?.Invoke(_attemptsCount, _attemptsCount + 1);
    }
}
