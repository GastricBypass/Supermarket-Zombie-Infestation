using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField]
    private Character _character;

    [SerializeField]
    private PlayerInput _playerInput;

    [SerializeField]
    private HitscanAttack _gunAttack;

    [SerializeField]
    private MeleeAttack _cleanAttack;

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

        if (_shootAction.IsPressed()) // TODO: or WasPressedThisFrame for semi auto fire
        {
            Shoot();
        }

        if (_cleanAction.IsPressed())
        {
            Clean();
        }
    }

    private void Move(Vector2 moveVector)
    {
        _character.Move(moveVector);
    }

    private void Shoot()
    {
        _gunAttack.DoAttack(transform.position, _aimDirection);
    }

    private void Clean()
    {
        _cleanAttack.DoAttack(transform.position, _aimDirection);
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
            _aimDirection = nextAimDirection.normalized; // TODO: normalize? shouldn't matter
        }
    }
}
