using System;
using UnityEngine;

[Serializable]
public class MeleeAttack : Attack
{
    public Vector2 Hitbox;
    public float OffsetDistance;

    public float Range => OffsetDistance + (Hitbox.y / 2);

    protected override void DoAttackInternal(Vector2 attackerPosition, Vector2 aimDirection)
    {
        var origin = attackerPosition + (aimDirection * OffsetDistance);
        var angle = Vector2.SignedAngle(Vector2.up, aimDirection);

        var hitResults = Physics2D.OverlapBoxAll(origin, Hitbox, angle, DamageLayers);

        DebugUtility.DrawBoxCast(origin, Hitbox, angle, aimDirection, 0);

        foreach (var hit in hitResults)
        {
            // TODO fix so you can't attack through walls.
            if (PhysicsUtility.HasLineOfSight(attackerPosition, hit.transform.position, BlockingLayers) &&
                hit.TryGetComponent<Character>(out var character))
            {
                character.TakeDamage(Damage);
            }
        }
    }
}
