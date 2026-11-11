public class HealthTextViewModel : TextViewModel<HudModel>
{
    protected override string GetText()
    {
        return $"{Model.CurrentHealth} / {Model.MaxHealth}";
    }
}
