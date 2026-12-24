namespace RaceLog;

public sealed class WorkProgress
{
    public string Stage { get; }
    public long Done { get; }
    public long Total { get; }

    public WorkProgress(string stage, long done, long total)
    {
        Stage = stage;
        Done = done;
        Total = total;
    }

    public int Percent => Total > 0 ? (int)(100L * Done / Total) : 0;
}
