using UnityEngine;

public class AnimationController : MonoBehaviour
{
    public void SetDirection(float xDirection)
    {
        if (xDirection > 0)
        {
            SetDirection(CharacterDirection.Right);
        }
        else if (xDirection < 0)
        {
            SetDirection(CharacterDirection.Left);
        }

        // do not change direction if xDirection is zero
    }

    public void SetDirection(CharacterDirection direction)
    {
        if (direction == CharacterDirection.Left)
        {
            transform.localScale = new Vector3(-1, transform.localScale.y, transform.localScale.z);
        }
        else if (direction == CharacterDirection.Right)
        {
            transform.localScale = new Vector3(1, transform.localScale.y, transform.localScale.z);
        }
    }
}

public enum CharacterDirection
{
    Left,
    Right
}
