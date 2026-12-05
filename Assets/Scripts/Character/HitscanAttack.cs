using System;
using System.Linq;
using UnityEngine;

[Serializable]
public class HitscanAttack : Attack
{
    public float Range = 10;
    public int PierceThroughEnemies = 0;

    public override void DoAttack(Vector2 attackerPosition, Vector2 aimDirection)
    {
        Debug.DrawRay(attackerPosition, aimDirection * Range, Color.red, 0.1f);

        // don't block BlockingLayers here in case the target is encased in a blocking object. Check LOS later.
        var raycastHits = Physics2D.RaycastAll(attackerPosition, aimDirection, Range, DamageLayers);

        var orderedHits = raycastHits.OrderBy(x => x.distance).ToList();

        for (int i = 0; i < PierceThroughEnemies + 1 && i < orderedHits.Count; i++)
        {
            if (orderedHits[i].collider != null && 
                orderedHits[i].collider.TryGetComponent<Damageable>(out var damageable) &&
                PhysicsUtility.HasLineOfSight(attackerPosition, orderedHits[i].transform.position, BlockingLayers))
            {
                DealDamage(damageable, attackerPosition);
            }
        }
    }
}
