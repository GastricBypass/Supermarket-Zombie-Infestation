using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField]
    private EnemySpawnOdds[] _enemyPrefabs;

    [SerializeField]
    private Vector2 _spawnIntervalRange = new Vector2(5, 10);

    private float _spawnCountdown = 0;

    private float _sumOfOdds = 0;

    private void Start()
    {
        for (int i = 0; i < _enemyPrefabs.Length; i++)
        {
            _sumOfOdds += _enemyPrefabs[i].SpawnOdds;
        }

        // don't spawn on the first frame
        _spawnCountdown = Random.Range(_spawnIntervalRange.x, _spawnIntervalRange.y);
    }

    private void FixedUpdate()
    {
        // TODO: limit maximum number of spawns
        if (_spawnCountdown <= 0)
        {
            _spawnCountdown = Random.Range(_spawnIntervalRange.x, _spawnIntervalRange.y);

            var newEnemy = Instantiate(SelectEnemyPrefab());
            newEnemy.transform.position = new Vector3(
                transform.position.x, 
                transform.position.y,
                newEnemy.transform.position.z);
        }
        else
        {
            _spawnCountdown -= Time.deltaTime;
        }
    }

    private Enemy SelectEnemyPrefab()
    {
        float currentSumCount = 0;
        var randomSelection = Random.Range(0, _sumOfOdds);
        for (int i = 0; i < _enemyPrefabs.Length; i++)
        {
            currentSumCount += _enemyPrefabs[i].SpawnOdds;
            if (randomSelection < currentSumCount)
            {
                return _enemyPrefabs[i].EnemyPrefab;
            }
        }

        throw new System.InvalidOperationException("Miscalculated enemy odds. Make sure at least one enemy in the spawn has non-zero odds");
    }
}
