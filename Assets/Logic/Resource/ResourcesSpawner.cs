using UnityEngine;

public class ResourcesSpawner : MonoBehaviour
{
    [SerializeField] private PoolOfResources _poolOfResources;
    [SerializeField] private CooldownService _cooldownService;
    [SerializeField] private float _spawnPositionRadius;

    private void Awake()
    {
        _poolOfResources.Create();
    }

    private void Update()
    {
        Spawning();
    }

    private void Spawning()
    {
        if (_poolOfResources.Resources == null || !_cooldownService.IsCooldownEnded)
        {
            return;
        }

        for (int i = 0; i < _poolOfResources.Resources.Length; i++)
        {
            if (_poolOfResources.Resources[i].IsInactive == false)
            {
                continue;
            }

            Resource resource = _poolOfResources.Get(i);

            Vector3 randomPosition = transform.position + new Vector3(
            Random.Range(-_spawnPositionRadius, _spawnPositionRadius),
            0f,
            Random.Range(-_spawnPositionRadius, _spawnPositionRadius));

            resource.Spawn(randomPosition);

            _cooldownService.Launch();

            return;
        }
    }
}