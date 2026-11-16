using UnityEngine;

public abstract class OnDeathEffect : MonoBehaviour
{
    [SerializeField]
    protected Character _character;

    private void Awake()
    {
        if (_character == null)
        {
            _character = GetComponent<Character>();
        }

        _character.OnDeath += OnDeath;
    }

    protected abstract void OnDeath();
}
