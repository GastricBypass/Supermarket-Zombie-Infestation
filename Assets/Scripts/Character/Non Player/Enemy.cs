using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField]
    private Character _character;

    [SerializeField]
    private MeleeAttack _meleeAttack;

    public Transform Target { get; set; }

    private void Awake()
    {
        if (_character == null)
        {
            _character = GetComponent<Character>();
        }
    }

    private void Update()
    {
        if (Target != null)
        {
            var distance = Target.position - transform.position;
            var aimDirection = distance.normalized;

            if (distance.magnitude < _meleeAttack.Range)
            {
                _character.Move(Vector2.zero);
                _character.QueueAttack(_meleeAttack, aimDirection);
            }
            else
            {
                _character.Move(aimDirection);
            }
        }
        else
        {
            _character.Move(Vector2.zero);
        }
    }
}
