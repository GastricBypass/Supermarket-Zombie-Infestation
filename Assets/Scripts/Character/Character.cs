using UnityEngine;

public class Character : MonoBehaviour
{
    [SerializeField]
    private Rigidbody2D _rigidbody;

    [SerializeField]
    private float _speed = 2;

    private void Start()
    {
        if (_rigidbody == null)
        {
            _rigidbody = GetComponent<Rigidbody2D>();
        }
    }

    private void Update()
    {
        
    }

    public void Move(Vector2 direction)
    {
        _rigidbody.linearVelocity = direction * _speed;
    }
}
