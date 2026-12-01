using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class Scanner
{
    [SerializeField] private int _radius;
    private Collider[] _colliders = new Collider[32];

    public List<Resource> FoundResorces { get; private set; } = new List<Resource>();

    public void Scanning(Transform transform)
    {
        FoundResorces.Clear();

        int count = Physics.OverlapSphereNonAlloc(transform.position, _radius, _colliders);

        for (int i = 0; i < count; i++)
        {
            if (_colliders[i].TryGetComponent<Resource>(out Resource resource))
            {
                FoundResorces.Add(resource);
            }
        }
    }
}