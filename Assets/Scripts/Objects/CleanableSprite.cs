using UnityEngine;

public class CleanableSprite : Damageable
{
    [SerializeField]
    private Sprite _fullHealthSprite;
    [SerializeField]
    private Sprite _halfHealthSprite;
    [SerializeField]
    private Sprite _noHealthSprite;

    [SerializeField]
    public SpriteRenderer _renderer;

    protected override void Awake()
    {
        base.Awake();

        if (_renderer == null)
        {
            _renderer = GetComponent<SpriteRenderer>();
        }

        SetSprite(_currentHealth);
    }

    public override void TakeDamage(float damage)
    {
        base.TakeDamage(damage);

        SetSprite(_currentHealth);
    }
    
    private void SetSprite(float newHealth)
    {
        var halfHealth = _maxHealth / 2;
        if (newHealth > halfHealth)
        {
            _renderer.sprite = _fullHealthSprite;
        }
        else if (newHealth > 0)
        {
            _renderer.sprite = _halfHealthSprite;
        }
        else
        {
            _renderer.sprite = _noHealthSprite;
        }
    }
}
