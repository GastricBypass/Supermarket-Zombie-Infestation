using UnityEngine;

public class CreateSpawnerOnDeath : OnDeathEffect
{
    [SerializeField]
    private EnemySpawner _enemySpawnerPrefab;

    protected override void OnDeath()
    {
        var newSpawner = Instantiate(_enemySpawnerPrefab);
        newSpawner.transform.position = new Vector3(
            transform.position.x,
            transform.position.y,
            newSpawner.transform.position.z);
    }
}
