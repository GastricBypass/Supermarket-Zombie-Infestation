using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField]
    private Enemy _enemyPrefab;

    [SerializeField]
    private Vector2 _spawnIntervalRange = new Vector2(5, 10);

    private float _spawnCountdown = 0;

    private void FixedUpdate()
    {
        if (_spawnCountdown <= 0)
        {
            _spawnCountdown = Random.Range(_spawnIntervalRange.x, _spawnIntervalRange.y);
            Instantiate(_enemyPrefab, transform.position, Quaternion.identity);
        }
        else
        {
            _spawnCountdown -= Time.deltaTime;
        }
    }
}
