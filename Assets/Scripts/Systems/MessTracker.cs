using UnityEngine;

public class MessTracker : MonoBehaviour
{
    private static MessTracker _instance;
    public static MessTracker Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindAnyObjectByType<MessTracker>();
            }

            return _instance;
        }
    }

    public float MessRemaining;
}
