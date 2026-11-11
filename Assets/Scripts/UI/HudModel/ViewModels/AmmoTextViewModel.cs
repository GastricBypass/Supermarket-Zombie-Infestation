public class AmmoTextViewModel : TextViewModel<HudModel>
{
    protected override string GetText()
    {
        return $"{Model.CurrentAmmo} / {Model.MaxAmmo}";
    }
}
