using UnityEngine;

public class ResourcesSpawner : MonoBehaviour
{
    [SerializeField] private CooldownService _cooldownService;
    [SerializeField] private float _spawnPositionRadius;

    private PoolOfResources _poolOfResources;

    private void Update()
    {
        Spawning();
    }

    public void Init(PoolOfResources poolOfResources)
    {
        _poolOfResources = poolOfResources;
    }

    private void Spawning()
    {
        if (!_cooldownService.IsCooldownEnded)
        {
            return;
        }

        Vector3 randomPosition = transform.position + new Vector3(
        Random.Range(-_spawnPositionRadius, _spawnPositionRadius),
        0f,
        Random.Range(-_spawnPositionRadius, _spawnPositionRadius));

        _poolOfResources.Get().Spawn(randomPosition);
        _cooldownService.Launch();
    }
}