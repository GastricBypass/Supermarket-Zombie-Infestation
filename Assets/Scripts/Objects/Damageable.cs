using UnityEngine;

public abstract class Damageable : MonoBehaviour
{
    [SerializeField]
    protected float _currentHealth = 1;
    [SerializeField]
    protected float _maxHealth = 1;

    public virtual void TakeDamage(float damage)
    {
        _currentHealth -= damage;

        if (_currentHealth <= 0)
        {
            _currentHealth = 0;
            Die();
        }

        if (_currentHealth > _maxHealth)
        {
            _currentHealth = _maxHealth;
        }
    }

    public virtual void Heal(float amount)
    {
        TakeDamage(-amount);
    }

    public virtual void Die()
    {
        // no-op
    }
}
