using System;
using UnityEngine;

[Serializable]
public class HitscanAttack : Attack
{
    public float Range;

    public override void DoAttack(Vector2 attackerPosition, Vector2 aimDirection)
    {
        Debug.Log("shoot!");
        Debug.DrawRay(attackerPosition, aimDirection * Range, Color.red, 0.1f);

        var collisionLayers = DamageLayers | BlockingLayers; // blocking layers will block the raycast when added
        var raycastHit = Physics2D.Raycast(attackerPosition, aimDirection, Range, collisionLayers);
        if (raycastHit.collider != null && raycastHit.collider.TryGetComponent<Damageable>(out var damageable))
        {
            damageable.TakeDamage(Damage);
        }
    }
}
