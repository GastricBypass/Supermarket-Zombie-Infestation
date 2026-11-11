using UnityEngine;

public class AmmoTextViewModel : TextViewModel<HudModel>
{
    protected override string GetText()
    {
        return $"{(int)Model.CurrentAmmo} / {(int)Model.MaxAmmo}";
    }
}
