using System.Collections;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Timeline;


public class Attack : MonoBehaviour
{
    public GameObject[] spawnPrefab;
    public GameObject particlePrefab;
    public float lifetime = .01f;

    private AudioSource soundEffect;

    void Start()
    {
        StartCoroutine(SelfDestruct());
        soundEffect = GetComponent<AudioSource>();
    }

    private IEnumerator SelfDestruct()
    {
        yield return new WaitForSeconds(lifetime);
        Destroy(gameObject);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.tag != "Box")
        {
            return;
        } 

        SpawnRandomItem();
        Explosion();
           
        Destroy(other.gameObject);
    }

    protected void SpawnRandomItem()
    {
            if (Random.Range(1, 1000) % 2 == 0)
            {
                int spawnItem = Random.Range(0, spawnPrefab.Length);

                //Potentially spawn item
                Instantiate(spawnPrefab[spawnItem], transform.position, spawnPrefab[spawnItem].transform.rotation);
            }
    }
    protected void Explosion()
    {
        Instantiate(particlePrefab, transform.position, particlePrefab.transform.rotation);
    }
}
