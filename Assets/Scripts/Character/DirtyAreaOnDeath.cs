using UnityEngine;

public class DirtyAreaOnDeath : OnDeathEffect
{
    [SerializeField]
    private RadialAttack DirtyAreasAttack;

    protected override void OnDeath()
    {
        DirtyAreasAttack.DoAttack(_character.transform.position, _character.AimDirection);
    }
}
