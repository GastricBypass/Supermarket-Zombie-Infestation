using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField]
    private Character _character;

    private Vector2 _aimDirection = new Vector2(0, -1);

    private void Awake()
    {
        if (_character == null)
        {
            _character = GetComponent<Character>();
        }
    }

    private void OnMove(InputValue value)
    {
        Debug.Log("move? " + value.Get<Vector2>());
        _character.Move(value.Get<Vector2>());
    }

    private void OnShoot(InputValue value)
    {
        Debug.Log("shoot! " + value.Get<float>());
        Debug.DrawRay(transform.position, _aimDirection, Color.red, 0.1f);
    }

    private void OnClean(InputValue value)
    {
        Debug.Log("clean! " + value.Get<float>());
    }

    private void OnAim(InputValue value)
    {

        // if mouse
        var screenPosition = value.Get<Vector2>();
        var worldPosition = Camera.main.ScreenToWorldPoint(new Vector3(screenPosition.x, screenPosition.y, -Camera.main.transform.position.z));
        _aimDirection = worldPosition - transform.position;

        Debug.Log("aim! " + _aimDirection);
    }
}
