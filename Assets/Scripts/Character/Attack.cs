using System;
using UnityEngine;
using System.Threading.Tasks;

[Serializable]
public abstract class Attack
{
    public LayerMask DamageLayers;
    public LayerMask BlockingLayers = PhysicsUtility.DefaultLayerMask;
    public float Damage;
    public float Delay;
    public float Cooldown;
    public float AmmoPerShot;

    protected bool _attackRunning;

    public void DoAttack(Vector2 attackerPosition, Vector2 aimDirection, Action<float> ReduceCharacterAmmo)
    {
        // TODO: broken!
        if (!_attackRunning)
        {
            Task.Run(() => DoAttackAsync(attackerPosition, aimDirection, ReduceCharacterAmmo));
        }
    }

    protected abstract void DoAttackInternal(Vector2 attackerPosition, Vector2 aimDirection);

    private async Task DoAttackAsync(Vector2 attackerPosition, Vector2 aimDirection, Action<float> ReduceCharacterAmmo)
    {
        Debug.Log("Attacking");
        _attackRunning = true;
        await Task.Delay((int)(Delay * 1000)); // seconds to milliseconds

        Debug.Log("Attacking internal");

        Task.Factory.StartNew(() =>
        {
            DoAttackInternal(attackerPosition, aimDirection);
        });
        Debug.Log("reduce ammo");
        ReduceCharacterAmmo(AmmoPerShot);
        Debug.Log("Done attacking internal");

        await Task.Delay((int)(Cooldown * 1000)); // seconds to milliseconds

        Debug.Log("Done attacking");
        _attackRunning = false;
    }
}
