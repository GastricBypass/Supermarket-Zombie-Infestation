using System;
using UnityEngine;

[Serializable]
public abstract class Attack
{
    public LayerMask DamageLayers;
    public LayerMask BlockingLayers = PhysicsUtility.DefaultLayerMask;
    public float Damage;
    public float AmmoPerShot;
    // Attacks define timing, but do not DO timing. Characters handle attack timing in FixedUpdate
    public float Delay;
    public float Cooldown;

    public abstract void DoAttack(Vector2 attackerPosition, Vector2 aimDirection);
}
