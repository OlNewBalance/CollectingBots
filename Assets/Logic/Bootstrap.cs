using UnityEngine;

public class Bootstrap : MonoBehaviour
{
    [SerializeField] private Base _base;
    [SerializeField] private BaseStatsView _baseStatsView;

    private void Start()
    {
        _base.BaseStats.OnStatsUpdated += _baseStatsView.ShowValue;
    }
}