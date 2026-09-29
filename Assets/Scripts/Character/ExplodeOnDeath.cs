using UnityEngine;

public class ExplodeOnDeath : MonoBehaviour
{
    [SerializeField]
    private EnemySpawner _enemySpawnerPrefab;

    private Character _character;

    private void Awake()
    {
        if (_character == null)
        {
            _character = GetComponent<Character>();
        }

        _character.OnDeath += OnDeath;
    }

    private void OnDeath()
    {
        var newSpawner = Instantiate(_enemySpawnerPrefab);
        newSpawner.transform.position = new Vector3(
            transform.position.x,
            transform.position.y,
            newSpawner.transform.position.z);
    }
}
