using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField]
    private Character _character;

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
            var direction = Target.transform.position - transform.position;
            _character.Move(direction.normalized);
        }
    }
}
