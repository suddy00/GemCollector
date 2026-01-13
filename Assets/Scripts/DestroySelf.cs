using UnityEngine;

public class DestroySelf : MonoBehaviour
{
    // Public variable to set the destruction delay in the Inspector
    public float delay = 1.5f;

    void Start()
    {
        // Destroy the GameObject (which this script is attached to) after the specified delay
        Destroy(gameObject, delay);
    }
}
