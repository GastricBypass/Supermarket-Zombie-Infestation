using UnityEngine;

public abstract class Interactable : MonoBehaviour
{
    public virtual void OnInteractionStarted(Character character)
    {
        // no-op
    }

    public virtual void OnInteractionHeld(Character character)
    {
        // no-op
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent<Character>(out var character))
        {
            character.NearbyInteractables.Add(this);
        }
    }

    public void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent<Character>(out var character))
        {
            character.NearbyInteractables.Remove(this);
        }
    }
}
