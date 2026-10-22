using System;
using UnityEngine;

[Serializable]
public class MeleeAttack : Attack
{
    public Vector2 Hitbox;
    public float OffsetDistance;

    public float Range => OffsetDistance + (Hitbox.y / 2);

    public override void DoAttack(Vector2 attackerPosition, Vector2 aimDirection)
    {
        var origin = attackerPosition + (aimDirection * OffsetDistance);
        var angle = Vector2.SignedAngle(Vector2.up, aimDirection);

        var hitResults = Physics2D.OverlapBoxAll(origin, Hitbox, angle, DamageLayers);

        DebugUtility.DrawBoxCast(origin, Hitbox, angle, aimDirection, 0);

        foreach (var hit in hitResults)
        {
            if (hit.TryGetComponent<Character>(out var character) &&
                PhysicsUtility.HasLineOfSight(attackerPosition, hit.transform.position, BlockingLayers)
                )
            {
                character.TakeDamage(Damage);
            }

            if (hit.TryGetComponent<CleanableSprite>(out var cleanableSprite))
            {
                cleanableSprite.SetAreaClean(origin, Hitbox, angle);
            }
        }
    }
}
