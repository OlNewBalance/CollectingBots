using System;
using UnityEngine;

[Serializable]
public class UnitManager
{
    [SerializeField] private float _unitMoveSpeed;
    [SerializeField] private Unit[] _units;

    public void Init(Vector3 baseCoordinates)
    {
        foreach (var unit in _units)
        {
            unit.Init(baseCoordinates, _unitMoveSpeed);
        }
    }

    public void DistributeWork(Scanner scanner)
    {
        foreach (Unit unit in _units)
        {
            if (unit.IsWorked)
                continue; // занятый юнит не мешает свободным

            foreach (Resource resource in scanner.FoundResorces)
            {
                if (resource.TryReserve() == false)
                    continue;

                resource.TryReserve();
                unit.StartWork();
                unit.SetTarget(resource.transform.position);
                break; // один юнит берёт один ресурс
            }
        }
    }
}