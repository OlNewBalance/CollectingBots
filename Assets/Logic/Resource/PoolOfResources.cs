using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Object = UnityEngine.Object;

[Serializable]
public class PoolOfResources
{
    [SerializeField] private Resource _resourcePrefab;

    private HashSet<Resource> _resources = new HashSet<Resource>();

    public Resource Get()
    {
        Resource resource = _resources.FirstOrDefault();
        return resource != null && _resources.Remove(resource) ? resource : Create();
    }

    public void Put(Resource resource) =>
        _resources.Add(resource);

    private Resource Create() =>
        Object.Instantiate(_resourcePrefab);
}