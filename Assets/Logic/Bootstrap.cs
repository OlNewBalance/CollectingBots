using UnityEngine;

public class Bootstrap : MonoBehaviour
{
    [SerializeField] private Base _base;
    [SerializeField] private BaseStatsView _baseStatsView;
    [SerializeField] private PoolOfResources _poolOfResources;
    [SerializeField] private ResourcesSpawner _resourceSpawner;

    private void Awake()
    {
        _base.Init(_poolOfResources);
        _resourceSpawner.Init(_poolOfResources);
    }

    private void Start()
    {
        _base.BaseStats.OnStatsUpdated += _baseStatsView.ShowValue;
    }

    private void OnDestroy()
    {
        _base.BaseStats.OnStatsUpdated -= _baseStatsView.ShowValue;
    }
}