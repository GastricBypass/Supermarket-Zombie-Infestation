using UnityEngine;

public class HealthbarViewModel : ImageViewModel<HudModel>
{
    protected override void OnModelChanged()
    {
        base.OnModelChanged();

        Image.fillAmount = Model.HealthPercent;
    }

    protected override Sprite GetSprite()
    {
        return Image.sprite;
    }
}
