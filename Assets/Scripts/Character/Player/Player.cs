using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField]
    private Character _character;

    [SerializeField]
    private PlayerTorsoController _torsoController;
    [SerializeField]
    private PlayerArmController _leftArmController;
    [SerializeField]
    private PlayerArmController _rightArmController;

    [SerializeField]
    private PlayerInput _playerInput;

    [SerializeField]
    private HitscanAttack _gunAttack;

    [SerializeField]
    private MeleeAttack _cleanAttack;

    [SerializeField]
    private float _raiseWeaponDelay = 3;

    private InputAction _aimAction;
    private InputAction _moveAction;
    private InputAction _shootAction;
    private InputAction _cleanAction;
    private InputAction _interactAction;

    private float _timeSinceLastAttack = 0;

    private static Player _instance;
    public static Player Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindAnyObjectByType<Player>();
            }

            return _instance;
        }
    }

    public Character Character => _character;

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
        _interactAction = _playerInput.actions["Interact"];
    }

    private void Update()
    {
        Move(_moveAction.ReadValue<Vector2>());
        Aim(_aimAction.ReadValue<Vector2>());
        Attack();
        Interact();
    }

    private void FixedUpdate()
    {
        if (_timeSinceLastAttack <= 0)
        {
            _leftArmController.Aiming = false;
            _rightArmController.Aiming = false;
        }
        else
        {
            _timeSinceLastAttack -= Time.deltaTime;
        }
    }

    private void OnDestroy()
    {
        _instance = null;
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
            _character.QueueAim(nextAimDirection.normalized);
        }

        _torsoController.SetDirection(nextAimDirection.x);

        var invertedAim = _torsoController.Direction == CharacterDirection.Left;
        if (_leftArmController.Aiming)
        {
            _leftArmController.SetAimDirection(nextAimDirection, invertedAim);
        }
        if (_rightArmController.Aiming)
        {
            _rightArmController.SetAimDirection(nextAimDirection, invertedAim);
        }
    }

    private void Move(Vector2 moveVector)
    {
        _character.QueueMove(moveVector);
        _torsoController.Running = moveVector.magnitude > 0;
    }

    private void Attack()
    {
        if (_shootAction.IsPressed()) // TODO: or WasPressedThisFrame for semi auto fire
        {
            _character.QueueAttack(_gunAttack);

            _timeSinceLastAttack = _raiseWeaponDelay;
            _leftArmController.Aiming = true;
            _rightArmController.Aiming = false;
        }
        else if (_cleanAction.IsPressed())
        {
            _character.QueueAttack(_cleanAttack);

            _timeSinceLastAttack = _raiseWeaponDelay;
            _leftArmController.Aiming = false;
            _rightArmController.Aiming = true;
        }
    }

    private void Interact()
    {
        if (_interactAction.WasPressedThisFrame())
        {
            _character.StartInteract();
        }

        _character.SetInteract(_interactAction.IsPressed());
    }
}
