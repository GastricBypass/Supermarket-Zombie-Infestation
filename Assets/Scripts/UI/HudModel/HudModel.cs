public class HudModel : Model
{
    public float MaxHealth => Player.Instance.Character.MaxHealth;
    public float CurrentHealth => Player.Instance.Character.CurrentHealth;
    public float MaxAmmo => Player.Instance.Character.MaxAmmo;
    public float CurrentAmmo => Player.Instance.Character.CurrentAmmo;
    public float HealthPercent => CurrentHealth / MaxHealth;
    public float AmmoPercent => CurrentAmmo / MaxAmmo;

    public float MessRemaining => MessTracker.Instance.MessRemaining;

    private void Start()
    {
        Player.Instance.Character.OnHealthChanged += Refresh;
        Player.Instance.Character.OnAmmoChanged += Refresh;
        MessTracker.Instance.OnMessRemainingChanged += Refresh;
    }
}
