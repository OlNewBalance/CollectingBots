using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class Scanner
{
    [SerializeField] private LayerMask _targetMask;
    [SerializeField] private int _radius;

    private Collider[] _colliders = new Collider[32];
    private List<Resource> _foundResources = new List<Resource>();

    public IReadOnlyList<Resource> FoundResources => _foundResources;

    public void Scanning(Transform transform, PoolOfResources poolOfResources)
    {
        _foundResources.Clear();

        int count = Physics.OverlapSphereNonAlloc(transform.position, _radius, _colliders, _targetMask);

        for (int i = 0; i < count; i++)
        {
            if (_colliders[i])
            {
                _foundResources.Add(poolOfResources.GetByCollider(_colliders[i]));
            }
        }
    }
}