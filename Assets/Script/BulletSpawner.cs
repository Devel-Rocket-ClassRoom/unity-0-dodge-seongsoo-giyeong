using UnityEngine;

public class BulletSpawner : MonoBehaviour
{
    public GameObject bulletPrefab;

    public GameObject[] gameObjects;
    public float spawnRateMin = 0.5f;
    public float spawnRateMax = 3f;


    private Transform target;

    private float spawnRate;
    private float timeAfterSpawn;
    
    void Start()
    {
        GameObject go = GameObject.FindWithTag("Player");
        if ( go != null )
        {
            target = go.transform;
        }

        spawnRate = Random.Range(spawnRateMin, spawnRateMax);
    }

    // Update is called once per frame
    void Update()
    {
        timeAfterSpawn += Time.deltaTime;
        if (timeAfterSpawn >= spawnRate)
        {
            timeAfterSpawn = 0f;
            spawnRate = Random.Range(spawnRateMin, spawnRateMax);
            
            GameObject bulletGo = Instantiate(gameObjects[Random.Range(0,gameObjects.Length)], 
            transform.position, transform.rotation);
            bulletGo.transform.LookAt(target);
        }
        
    }
}
