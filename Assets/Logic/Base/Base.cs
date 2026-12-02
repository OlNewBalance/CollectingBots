using System.Collections;
using UnityEngine;

public class Base : MonoBehaviour
{
    [SerializeField] private Scanner _scanner;
    [SerializeField] private UnitManager _unitManager;

    public BaseStats BaseStats { get; private set; } = new BaseStats();

    private void Awake()
    {
        _unitManager.Init(gameObject.transform.position);

        StartCoroutine(ScanAndDistributionRoutine());
    }

    private void Update()
    {
        _scanner.Scanning(transform);
    }

    //private void OnCollisionEnter(Collision other)
    //{
    //    if (other.gameObject.TryGetComponent(out Unit unit) == false)
    //    {
    //        return;
    //    }

    //    if (unit.HasResource() == true)
    //    {
    //        BaseStats.AddResource();
    //        unit.Drop();
    //    }
    //}

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.TryGetComponent(out Unit unit) == false)
        {
            return;
        }

        if (unit.HasResource() == true)
        {
            BaseStats.AddResource();
            unit.Drop();
        }
    }

    private IEnumerator ScanAndDistributionRoutine()
    {
        while (true)
        {
            yield return new WaitForEndOfFrame();
            _scanner.Scanning(transform);
            _unitManager.DistributeWork(_scanner);
        }
    }
}