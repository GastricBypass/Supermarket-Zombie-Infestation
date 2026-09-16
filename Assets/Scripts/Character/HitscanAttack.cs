using System;
using UnityEngine;

[Serializable]
public class HitscanAttack : Attack
{
    public float Range;

    protected override void DoAttackInternal(Vector2 attackerPosition, Vector2 aimDirection)
    {
        Debug.Log("shoot!");
        Debug.DrawRay(attackerPosition, aimDirection * Range, Color.red, 0.1f);

        var raycastHit = Physics2D.Raycast(attackerPosition, aimDirection, Range, CollisionLayers);
        if (raycastHit.collider != null && raycastHit.collider.TryGetComponent<Character>(out var character))
        {
            character.TakeDamage(Damage);
        }
    }
}
