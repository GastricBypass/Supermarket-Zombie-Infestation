using UnityEngine;

public class EnemyAggroArea : MonoBehaviour
{
    [SerializeField]
    private Enemy _enemy;

    [SerializeField]
    private LayerMask _visionBlockingLayers = PhysicsUtility.DefaultLayerMask;

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (_enemy.Target == null) // only find new targets if we don't currently have a target
        {
            var hasLineOfSight = PhysicsUtility.HasLineOfSight(_enemy.transform.position, collision.transform.position, _visionBlockingLayers);
            if (hasLineOfSight && collision.TryGetComponent<Player>(out _))
            {
                _enemy.Target = collision.transform;
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (_enemy.Target == collision.transform)
        {
            _enemy.Target = null;
        }
    }
}