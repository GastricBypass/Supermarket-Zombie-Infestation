using System;
using UnityEngine;
using System.Threading.Tasks;

[Serializable]
public abstract class Attack
{
    public LayerMask DamageLayers;
    public LayerMask BlockingLayers = PhysicsUtility.DefaultLayerMask;
    public float Damage;
    public float Cooldown;

    protected bool _canAttack = true;

    public void DoAttack(Vector2 attackerPosition, Vector2 aimDirection)
    {
        if (_canAttack)
        {
            DoAttackInternal(attackerPosition, aimDirection);
            Task.Run(() => WaitForCooldown());
        }
    }

    protected abstract void DoAttackInternal(Vector2 attackerPosition, Vector2 aimDirection);

    private async Task WaitForCooldown()
    {
        _canAttack = false;
        await Task.Delay((int)(Cooldown * 1000)); // seconds to milliseconds
        _canAttack = true;
    }
}
