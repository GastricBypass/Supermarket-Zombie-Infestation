using System;
using UnityEngine;

[Serializable]
public class ProjectileAttack : Attack
{
    public float Speed;
    public GameObject ProjectilePrefab;

    protected override void DoAttackInternal(Vector2 attackerPosition, Vector2 aimDirection)
    {
        // TODO
        GameObject.Instantiate(ProjectilePrefab);
    }
}
