using System;
using UnityEngine;

[Serializable]
public class RadialAttack : Attack
{
    public float AttackRadius;
    public float OffsetDistance;

    public float Range => OffsetDistance + AttackRadius;

    public override void DoAttack(Vector2 attackerPosition, Vector2 aimDirection)
    {
        var origin = attackerPosition + (aimDirection * OffsetDistance);
        var hitResults = Physics2D.OverlapCircleAll(origin, AttackRadius, DamageLayers);

        foreach (var hit in hitResults)
        {
            if (hit.TryGetComponent<Damageable>(out var damageable) &&
                PhysicsUtility.HasLineOfSight(attackerPosition, hit.transform.position, BlockingLayers))
            {
                DealDamage(damageable, attackerPosition);
            }
        }
    }
}
