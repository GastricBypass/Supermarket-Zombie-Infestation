using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField]
    private Character _character;

    [SerializeField]
    private PlayerInput _playerInput;

    [SerializeField]
    private LayerMask _attackLayerMask;

    private Vector2 _aimDirection = new Vector2(0, -1);

    private InputAction _aimAction;
    private InputAction _moveAction;
    private InputAction _shootAction;
    private InputAction _cleanAction;

    private void Awake()
    {
        if (_character == null)
        {
            _character = GetComponent<Character>();
        }

        if (_playerInput == null)
        {
            _playerInput = GetComponent<PlayerInput>();
        }

        _aimAction = _playerInput.actions["Aim"];
        _moveAction = _playerInput.actions["Move"];
        _shootAction = _playerInput.actions["Shoot"];
        _cleanAction = _playerInput.actions["Clean"];
    }

    private void Update()
    {
        Move(_moveAction.ReadValue<Vector2>());
        Aim(_aimAction.ReadValue<Vector2>());

        if (_shootAction.WasPressedThisFrame()) // TODO: or IsPressed for automatic fire
        {
            Attack();
        }

        if (_cleanAction.IsPressed()) // TODO: or WasPressedThisFrame for semi auto fire
        {
            Clean();
        }
    }

    private void Move(Vector2 moveVector)
    {
        _character.Move(moveVector);
    }

    private void Attack()
    {
        Debug.Log("shoot!");
        Debug.DrawRay(transform.position, _aimDirection, Color.red, 0.1f);

        var raycastHit = Physics2D.Raycast(transform.position, _aimDirection, Mathf.Infinity, _attackLayerMask);
        if (raycastHit.collider != null && raycastHit.collider.TryGetComponent<Character>(out var character))
        {
            character.TakeDamage(1);
        }
    }

    private void Clean()
    {
        Debug.Log("clean!");
    }

    private void Aim(Vector2 aimVector)
    {
        Vector2 nextAimDirection;

        if (_playerInput.currentControlScheme == "Keyboard")
        {
            var screenPosition = aimVector;
            var worldPosition = Camera.main.ScreenToWorldPoint(new Vector3(screenPosition.x, screenPosition.y, -Camera.main.transform.position.z));
            nextAimDirection = worldPosition - transform.position;
        }
        else
        {
            nextAimDirection = aimVector;
        }

        if (nextAimDirection != Vector2.zero)
        {
            _aimDirection = nextAimDirection;//.normalized; // TODO: normalize? shouldn't matter
        }
    }
}

[Serializable]
public struct Attack
{
    public float Damage;
    public float Range;
}
