using UnityEngine;

public class PlayerArmController : AnimationController
{
    [SerializeField]
    private Vector3 rotationPivot;

    private bool _aiming;
    public bool Aiming
    {
        get {
            return _aiming;

        }
        set
        {
            _aiming = value;
            if (!_aiming)
            {
                ResetAimDirection();
            }
            Animator.SetBool("Aiming", _aiming);
        }
    }

    public void SetAimDirection(Vector2 direction, bool inverted)
    {
        Vector2 pivotPosition = transform.position + rotationPivot;
        var angle = Vector2.SignedAngle(pivotPosition, direction);
        //transform.RotateAround(pivotPosition, Vector3.back, angle);

        transform.rotation = Quaternion.Euler(0, 0, inverted ? angle + 180 :angle);
    }

    public void ResetAimDirection()
    {
        transform.rotation = Quaternion.identity;
    }
}
