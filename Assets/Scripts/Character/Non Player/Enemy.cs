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
            _character.Move(distance.normalized);

            //if (distance < _meleeAttack.)
        }
    }
}
