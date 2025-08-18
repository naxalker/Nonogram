public class LevelVictorySignal
{
    public float ElapsedTime { get; }

    public LevelVictorySignal(
        float elapsedTime)
    {
        ElapsedTime = elapsedTime;
    }
}

public class AttemptSpentSignal
{
}

public class ProgressResetSignal
{
}