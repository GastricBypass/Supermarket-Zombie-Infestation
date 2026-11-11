public class MessRemainingTextViewModel : TextViewModel<HudModel>
{
    protected override string GetText()
    {
        return Model.MessRemaining.ToString();
    }
}
