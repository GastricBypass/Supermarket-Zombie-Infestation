using UnityEngine;

public class EnemyAggroArea : MonoBehaviour
{
    [SerializeField]
    private Enemy _enemy;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent<Player>(out _))
        {
            _enemy.Target = collision.transform;
        }
    }
}