using System;

public class BaseStats
{
    private int _resourceCount;

    public event Action<int> OnStatsUpdated;

    public void AddResource()
    {
        _resourceCount++;
        OnStatsUpdated?.Invoke(_resourceCount);
    }
}