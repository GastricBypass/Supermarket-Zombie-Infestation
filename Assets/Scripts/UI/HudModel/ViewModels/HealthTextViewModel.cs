using UnityEngine;

public class HealthTextViewModel : TextViewModel<HudModel>
{
    protected override string GetText()
    {
        return $"{(int)Model.CurrentHealth} / {(int)Model.MaxHealth}";
    }
}
