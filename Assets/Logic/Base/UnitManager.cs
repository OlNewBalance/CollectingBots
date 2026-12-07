using System;
using UnityEngine;

[Serializable]
public class UnitManager
{
    [SerializeField] private Unit[] _units;

    public void Init(Vector3 baseCoordinates)
    {
        foreach (var unit in _units)
        {
            unit.Init(baseCoordinates);
        }
    }

    public void DistributeWork(Scanner scanner)
    {
        foreach (Unit unit in _units)
        {
            if (unit.IsWorked)
                continue;

            foreach (Resource resource in scanner.FoundResources)
            {
                if (resource.TryReserve() == false)
                    continue;

                resource.TryReserve();
                unit.StartWork();
                unit.SetTarget(resource.transform.position);
                break;
            }
        }
    }
}