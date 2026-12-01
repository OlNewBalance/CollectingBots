using System;
using UnityEngine;
using Object = UnityEngine.Object;

[Serializable]
public class PoolOfResources
{
    [SerializeField] private Resource _resourcePrefab;
    [SerializeField] private int _size = 10;

    public Resource[] Resources { get; private set; }

    public void Create()
    {
        Resources = new Resource[_size];

        for (int i = 0; i < Resources.Length; i++)
        {
            Resources[i] = Object.Instantiate(_resourcePrefab);
        }
    }

    public Resource Get(int index) =>
        Resources[index];
}