using System;

[Serializable]
public struct DamageFalloffRange
{
    public float Range;
    public float DamageMultiplier;

    public static readonly DamageFalloffRange Default = new DamageFalloffRange()
    {
        Range = 0,
        DamageMultiplier = 1
    };
}
