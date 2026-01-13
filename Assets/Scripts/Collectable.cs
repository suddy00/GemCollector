using UnityEngine;

public class Collectable : MonoBehaviour
{

    public float delay = 1.5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void OnDisable()
    {
        Destroy(gameObject, delay);
    }

}
