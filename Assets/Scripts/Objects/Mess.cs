using UnityEngine;

public class Mess : MonoBehaviour
{
    [SerializeField]
    private Damageable _damageable;

    [SerializeField]
    private float _messValue = 1;

    private void Start()
    {
        if (_damageable == null)
        {
            _damageable = GetComponent<Damageable>();
        }

        _damageable.OnDeath += OnDeath;
        _damageable.OnRevive += OnRevive;

        MessTracker.Instance.MessRemaining += _messValue;
    }

    private void OnDeath()
    {
        MessTracker.Instance.MessRemaining -= _messValue;
    }

    private void OnRevive()
    {
        MessTracker.Instance.MessRemaining += _messValue;
    }
}
