using System;
using UnityEngine;

public class Damageable : MonoBehaviour
{
    [SerializeField]
    protected float _currentHealth = 1;
    [SerializeField]
    protected float _maxHealth = 1;

    // this event could be static and we could subscribe to check WHO died? Is that any better?
    // or we could bring in a DeathEffect class and give this class a list of those to run on death
    public event Action OnDeath; // TODO: This could eat performance to have events on so many enemies
    public event Action OnRevive;
    public event Action OnHealthChanged;

    public float MaxHealth => _maxHealth;
    public float CurrentHealth => _currentHealth;

    public Collider2D Collider { get; private set; }

    protected virtual void Awake()
    {
        Collider = GetComponent<Collider2D>();
    }

    public virtual void TakeDamage(float damage)
    {
        if (_currentHealth == 0)
        {
            if (damage >= 0)
            {
                // if we're already dead, don't constantly trigger the OnDeath effects
                // but allow the damageable to be healed if the damage is negative.
                return;
            }
            else
            {
                // damage is negative, so we're healing while dead and we should trigger revive
                OnRevive();
            }
        }

        _currentHealth -= damage;
        Debug.Log($"{name} takes {damage} damage");

        if (_currentHealth <= 0)
        {
            _currentHealth = 0;
            Die();
        }

        if (_currentHealth > _maxHealth)
        {
            _currentHealth = _maxHealth;
        }

        OnHealthChanged?.Invoke();
    }

    public virtual void Heal(float amount)
    {
        TakeDamage(-amount);
    }

    public virtual void Die()
    {
        OnDeath?.Invoke();
    }

    public virtual void Revive()
    {
        OnRevive?.Invoke();
    }
}
