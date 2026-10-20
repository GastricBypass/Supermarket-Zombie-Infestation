using UnityEngine;

public class EnemyAggroArea : MonoBehaviour
{
    [SerializeField]
    private Enemy _enemy;

    [SerializeField]
    private LayerMask _visionBlockingLayers = PhysicsUtility.DefaultLayerMask;

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (_enemy.Target == null && collision.TryGetComponent<Player>(out _)) // only find new targets if we don't currently have a target
        {
            var hasLineOfSight = PhysicsUtility.HasLineOfSight(_enemy.transform.position, collision.transform.position, _visionBlockingLayers);
            if (hasLineOfSight)
            {
                _enemy.Target = collision;
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (_enemy.Target == collision)
        {
            _enemy.Target = null;
        }
    }
}