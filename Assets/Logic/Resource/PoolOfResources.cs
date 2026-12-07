using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

[Serializable]
public class PoolOfResources
{
    [SerializeField] private Resource _resourcePrefab;

    private List<Resource> _resources = new List<Resource>();
    private Dictionary<Collider, Resource> _resourcesByCollider = new Dictionary<Collider, Resource>();

    public Resource Get()
    {
        foreach (Resource resource in _resources)
        {
            if (resource.IsInactive)
                return resource;
        }

        return Create();
    }

    private Resource Create()
    {
        Resource resource = Object.Instantiate(_resourcePrefab);

        _resources.Add(resource);
        _resourcesByCollider.Add(resource.Collider, resource);

        return resource;
    }

    public Resource GetByCollider(Collider collider) => _resourcesByCollider[collider];
}