public class WaterRefillStation : Interactable
{
    private float _ammoRefillRate = 0.5f;

    public override void OnInteractionHeld(Character character)
    {
        character.AddAmmo(_ammoRefillRate);
    }
}
