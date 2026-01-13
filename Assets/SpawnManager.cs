using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject[] spawnPrefab;
    private float spawnRangeX = 8;
    private float spawnPosZ = 8;

    private float startDelay = 2;
    private float spawnInterval = 2f;
    public bool spawning {get; set;}

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawning = true;
        InvokeRepeating("SpawnRandomItem", startDelay, spawnInterval);
    }

    // Update is called once per frame
    void Update()
    {
    }

    public void SpawnRandomItem()
    {
        if (spawning)
        {
            int spawnItem = Random.Range(0, spawnPrefab.Length);

            //Randomly generate animal index and spawn position
            Vector3 spawnPos = new Vector3(Random.Range(-spawnRangeX, spawnRangeX), 1, Random.Range(-spawnPosZ, spawnPosZ));


            Instantiate(spawnPrefab[spawnItem], spawnPos, spawnPrefab[spawnItem].transform.rotation);
        }
    }
}
