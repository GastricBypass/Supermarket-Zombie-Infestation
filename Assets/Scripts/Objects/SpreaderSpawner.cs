using UnityEngine;

public class SpreaderSpawner : MonoBehaviour
{
    [SerializeField]
    private Damageable _damageable;
    [SerializeField]
    private Spreader _spreaderPrefab;
    [SerializeField]
    private Vector2 _spawnIntervalRange = new Vector2(60, 120);
    [SerializeField]
    private Vector2 _spawnAreaRange = new Vector2(1, 1);

    private float _timeRemaining;

    private Spreader _spawnedSpreader;

    private void Start()
    {
        ResetSpawnTimer();

        _damageable.OnRevive += OnSpawnerRevive;
    }

    private void FixedUpdate()
    {
        if (_damageable.CurrentHealth <= 0 || _spawnedSpreader != null)
        {
            // don't run spawning if the spawner has been killed or this spawner has already spawned a spreader
            return;
        }

        if (_timeRemaining <= 0)
        {
            // direction only matters if we decide to add an offset
            _spawnedSpreader = Instantiate(_spreaderPrefab, transform);
            var randomX = Random.Range(-_spawnAreaRange.x, _spawnAreaRange.x) + _damageable.Collider.bounds.center.x;
            var randomY = Random.Range(-_spawnAreaRange.y, _spawnAreaRange.y) + _damageable.Collider.bounds.center.y; ;

            _spawnedSpreader.transform.position = new Vector3(randomX, randomY, _spawnedSpreader.transform.position.z);
            _spawnedSpreader.OnDeath += OnSpreaderDeath;

            ResetSpawnTimer();
        }
        else
        {
            _timeRemaining -= Time.deltaTime;
        }
    }

    private void ResetSpawnTimer()
    {
        _timeRemaining = Random.Range(_spawnIntervalRange.x, _spawnIntervalRange.y);
    }

    private void OnSpawnerRevive()
    {
        ResetSpawnTimer();
    }

    private void OnSpreaderDeath()
    {
        _spawnedSpreader = null;
    }
}
