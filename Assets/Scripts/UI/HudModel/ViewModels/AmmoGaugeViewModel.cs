using UnityEngine;

public class AmmoGaugeViewModel : ImageViewModel<HudModel>
{
    protected override void OnModelChanged()
    {
        base.OnModelChanged();

        Image.fillAmount = Model.AmmoPercent;
    }

    protected override Sprite GetSprite()
    {
        return Image.sprite;
    }
}
