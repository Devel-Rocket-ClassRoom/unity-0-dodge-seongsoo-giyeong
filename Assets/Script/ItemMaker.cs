using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class ItemMaker : MonoBehaviour
{
    public GameObject[] items;

    private Transform target;
    public float spawnRateMin = 5f;
    public float spawnRateMax = 10f;
    private float spawnRate;
    private float timeAfterSpawn;

    void Start()
    {
        spawnRate = Random.Range(spawnRateMin, spawnRateMax);

    }

    // Update is called once per frame
    void Update()
    {
        GameObject go = GameObject.FindWithTag("Player");
        if (go != null)
        {
            target = go.transform;
        }
        timeAfterSpawn += Time.deltaTime;
        if (timeAfterSpawn > spawnRate)
        {
            timeAfterSpawn = 0f;
            spawnRate = Random.Range(spawnRateMin, spawnRateMax);
            int pick = Random.Range(1, 5);
            Vector3 v1 = target.position;
            switch (pick)
            {
                case 1:
                    v1.x -= 5;
                    break;
                case 2:
                    v1.x += 5;
                    break;
                case 3:
                    v1.z -= 5;
                    break;
                case 4:
                    v1.z += 5;
                    break;
            }
            float distance = Vector3.Distance(v1, new Vector3(0f, 0f, 0f));
            if (distance < 10)
            {
                GameObject item = Instantiate(items[Random.Range(0, items.Length)], v1, target.rotation);
            }

        }
        

    }
}
