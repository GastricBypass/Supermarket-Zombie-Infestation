using System;
using UnityEngine;
using System.Threading.Tasks;

[Serializable]
public class Attack
{
    public AttackType Type;
    public float Damage;
    public float Range;
    public float Cooldown;
    public LayerMask CollisionLayers;

    private bool _canAttack = true;

    public void Perform(Vector2 attackerPosition, Vector2 aimDirection)
    {
        if (!_canAttack)
        {
            return;
        }

        switch (Type)
        {
            case AttackType.Melee:
                PerformMeleeAttack(attackerPosition, aimDirection);
                break;
            case AttackType.Hitscan:
                PerformHitscanAttack(attackerPosition, aimDirection);
                break;
            case AttackType.Projectile:
                PerformProjectileAttack(attackerPosition, aimDirection);
                break;
        }

        Task.Run(() => WaitForCooldown());
    }

    private void PerformMeleeAttack(Vector2 attackerPosition, Vector2 aimDirection)
    {

    }

    private void PerformHitscanAttack(Vector2 attackerPosition, Vector2 aimDirection)
    {
        Debug.Log("shoot!");
        Debug.DrawRay(attackerPosition, aimDirection * Range, Color.red, 0.1f);

        var raycastHit = Physics2D.Raycast(attackerPosition, aimDirection, Range, CollisionLayers);
        if (raycastHit.collider != null && raycastHit.collider.TryGetComponent<Character>(out var character))
        {
            character.TakeDamage(Damage);
        }
    }

    private void PerformProjectileAttack(Vector2 attackerPosition, Vector2 aimDirection)
    {

    }

    private async Task WaitForCooldown()
    {
        _canAttack = false;
        await Task.Delay((int)(Cooldown * 1000)); // seconds to milliseconds
        _canAttack = true;
    }
}

public enum AttackType
{
    Melee,
    Hitscan,
    Projectile
}
