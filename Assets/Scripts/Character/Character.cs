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


    private void Start()
    {
        if (_rigidbody == null)
        {
            _rigidbody = GetComponent<Rigidbody2D>();
        }
    }

    public void Move(Vector2 direction)
    {
        _rigidbody.linearVelocity = direction * _speed;
    }

    public void TakeDamage(float damage)
    {
        _currentHealth -= damage;
        if (_currentHealth <= 0)
        {
            _currentHealth = 0;
            // TODO: die
            Destroy(gameObject);
        }
    }
}
