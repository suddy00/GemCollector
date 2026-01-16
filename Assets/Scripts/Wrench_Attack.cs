using Unity.VisualScripting;
using UnityEngine;

// INHERITANCE
public class Wrench_Attack : Attack
{

    // POLYMORPHISM
    void OnTriggerEnter(Collider other)
    {
        if (other.tag != "Box" && other.tag != "Barricade")
        {
            return;
        }

        SpawnRandomItem();
        Explosion();

        Destroy(other.gameObject);
    }

}
