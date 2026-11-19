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

    private void Start()
    {
        _timeRemaining = Random.Range(_spawnIntervalRange.x, _spawnIntervalRange.y);
    }

    private void FixedUpdate()
    {
        if (_damageable.CurrentHealth <= 0)
        {
            return;
        }

        if (_timeRemaining <= 0)
        {
            // direction only matters if we decide to add an offset
            var spreader = Instantiate(_spreaderPrefab, transform);
            var randomX = Random.Range(-_spawnAreaRange.x, _spawnAreaRange.x) + _damageable.Collider.bounds.center.x;
            var randomY = Random.Range(-_spawnAreaRange.y, _spawnAreaRange.y) + _damageable.Collider.bounds.center.y; ;

            spreader.transform.position = new Vector3(randomX, randomY, spreader.transform.position.z);

            _timeRemaining = Random.Range(_spawnIntervalRange.x, _spawnIntervalRange.y);
        }
        else
        {
            _timeRemaining -= Time.deltaTime;
        }
    }
}
