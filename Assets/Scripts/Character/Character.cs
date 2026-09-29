using System;
using UnityEngine;

public class Character : MonoBehaviour
{
    [SerializeField]
    private Rigidbody2D _rigidbody;
    [SerializeField]
    private float _speed = 2;
    [SerializeField]
    private float _currentHealth = 1;
    [SerializeField]
    private float _maxHealth = 1;
    [SerializeField]
    private float _ammoReserve = 100;
    [SerializeField]
    private float _ammoReserveMax = 100;

    private Vector2 _inputMoveDirection = Vector2.zero;
    private Vector2 _inputAimDirection = Vector2.zero;
    private Attack _inputAttack;

    private float _attackDelayTime;
    private float _attackCooldownTime;
    private bool _attackPerformed;

    public float MoveSpeedMultiplier { get; set; } = 1;

    // this event could be static and we could subscribe to check WHO died? Is that any better?
    public event Action OnDeath; // TODO: This is going to eat performance to have events on so many enemies

    public Collider2D Collider { get; private set; }

    private void Start()
    {
        if (_rigidbody == null)
        {
            _rigidbody = GetComponent<Rigidbody2D>();
        }

        Collider = GetComponent<Collider2D>();
    }

    private void FixedUpdate()
    {
        _rigidbody.linearVelocity = _inputMoveDirection * _speed * MoveSpeedMultiplier;

        if (_inputAttack != null)
        {
            RunAttack();
        }
    }

    public void QueueAim(Vector2 direction)
    {
        _inputAimDirection = direction;
    }

    public void QueueMove(Vector2 direction)
    {
        _inputMoveDirection = direction;
    }

    public void QueueAttack(Attack attack)
    {
        if (_inputAttack != null)
        {
            // don't queue an attack while one is in progress
            // TODO: consider input buffering here (probably unnecessary)
            return;
        }

        _inputAttack = attack;
        _attackDelayTime = attack.Delay;
        _attackCooldownTime = attack.Cooldown;
    }

    public void TakeDamage(float damage)
    {
        _currentHealth -= damage;
        if (_currentHealth <= 0)
        {
            _currentHealth = 0;
            Die();
        }
    }

    private void RunAttack()
    {
        if (_attackDelayTime > 0)
        {
            _attackDelayTime -= Time.deltaTime;
        }
        else if (!_attackPerformed)
        {
            if (_ammoReserve >= _inputAttack.AmmoPerShot)
            {
                _inputAttack.DoAttack(transform.position, _inputAimDirection);
                ReduceAmmo(_inputAttack.AmmoPerShot);
            }
            else
            {
                // TODO: Out of ammo effect
            }
            _attackPerformed = true;
        }
        else if (_attackCooldownTime > 0)
        {
            _attackCooldownTime -= Time.deltaTime;
        }
        else
        {
            _inputAttack = null;
            _attackPerformed = false;
        }
    }

    private void ReduceAmmo(float amount)
    {
        _ammoReserve -= amount;
        // TODO: update ammo display with events
        //OnAmmoChanged?.Invoke();
    }

    private void Die()
    {
        //var deathEffects = GetComponents<OnDeathEffect>();
        //foreach (var effect in deathEffects)
        //{
        //    effect.OnDeath();
        //}

        OnDeath?.Invoke();

        // TODO: death animation, etc

        Destroy(gameObject);
    }
}
