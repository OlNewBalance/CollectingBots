using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

[Serializable]
public class PoolOfResources
{
    [SerializeField] private Resource _resourcePrefab;

    private HashSet<Resource> _resources = new HashSet<Resource>();

    public Resource Get()
    {
        foreach (Resource resource in _resources)
        {
            _resources.Remove(resource);

            return resource;
        }

        return Create();
    }

    public void Put(Resource resource) =>
        _resources.Add(resource);

    private Resource Create() =>
        Object.Instantiate(_resourcePrefab);
}