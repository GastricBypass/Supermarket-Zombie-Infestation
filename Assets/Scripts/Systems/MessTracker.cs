using System;
using UnityEngine;

public class MessTracker : MonoBehaviour
{
    public Action OnMessRemainingChanged;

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

    private float _messRemaining = 0;
    public float MessRemaining
    {
        get
        {
            return _messRemaining;
        }
        set
        {
            _messRemaining = value;
            OnMessRemainingChanged?.Invoke();
        }
    }

    private void OnDestroy()
    {
        _instance = null;
    }
}
