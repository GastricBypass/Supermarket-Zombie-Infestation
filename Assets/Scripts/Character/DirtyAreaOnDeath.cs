using UnityEngine;

public class DirtyAreaOnDeath : OnDeathEffect
{
    [SerializeField]
    private MeleeAttack DirtyAreasAttack;

    protected override void OnDeath()
    {
        DirtyAreasAttack.DoAttack(_character.transform.position, _character.AimDirection);
    }
}
