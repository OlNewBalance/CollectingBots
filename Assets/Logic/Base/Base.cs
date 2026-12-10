using System.Collections;
using UnityEngine;

public class Base : MonoBehaviour
{
    [SerializeField] private Scanner _scanner;
    [SerializeField] private UnitManager _unitManager;

    [SerializeField] private float _scanDelay = 8f;

    private PoolOfResources _poolOfResources;

    public BaseStats BaseStats { get; private set; } = new BaseStats();

    private void Awake()
    {
        _unitManager.Init(gameObject.transform.position);

        StartCoroutine(ScanAndDistributionRoutine());
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.TryGetComponent(out Unit unit) == false)
        {
            return;
        }

        if (unit.HasResource() == true)
        {
            BaseStats.AddResource();
            _poolOfResources.Put(unit.Drop());
        }
    }

    public void Init(PoolOfResources poolOfResources) =>
        _poolOfResources = poolOfResources;

    private IEnumerator ScanAndDistributionRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(_scanDelay);
            _scanner.Scanning(transform);
            _unitManager.DistributeWork(_scanner);
        }
    }
}