using System;
using Zenject;

// Hints the player can use without watching an ad.
public class HintsManager : IInitializable, IDisposable, IResettable
{
    private const string FREE_HINTS_KEY = "FreeHints";

    private readonly SignalBus _signalBus;

    public HintsManager(SignalBus signalBus)
    {
        _signalBus = signalBus;

        FreeHints = PlatformBridge.Service.GetInt(FREE_HINTS_KEY, 0);
    }

    public int FreeHints { get; private set; }

    public void Initialize()
    {
        _signalBus.Subscribe<ProgressResetSignal>(ResetProgress);
    }

    public void Dispose()
    {
        _signalBus.Unsubscribe<ProgressResetSignal>(ResetProgress);
    }

    public void AddFreeHints(int count)
    {
        SetFreeHints(FreeHints + count);
    }

    public void SpendFreeHint()
    {
        SetFreeHints(FreeHints - 1);
    }

    public void ResetProgress()
    {
        SetFreeHints(0);
    }

    private void SetFreeHints(int count)
    {
        FreeHints = count;

        PlatformBridge.Service.SetInt(FREE_HINTS_KEY, FreeHints);
        PlatformBridge.Service.Save();
    }
}
