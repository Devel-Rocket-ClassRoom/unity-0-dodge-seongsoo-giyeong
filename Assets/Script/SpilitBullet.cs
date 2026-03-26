using UnityEngine;

public class SpilitBullet : MonoBehaviour
{

    public float speed = 5f;

    private float spawnRate;
    public GameObject bullet;
    private Rigidbody rb;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.linearVelocity = transform.forward * speed;

        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerController player = other.GetComponent<PlayerController>();
            player.Die();
        }
    }
    // Update is called once per frame
    void Update()
    {
        spawnRate += Time.deltaTime;
        if(spawnRate > 1)
        {
            spawnRate = 0;
            GameObject spilit1 = Instantiate(bullet, transform.position, transform.rotation);
            GameObject spilit2 = Instantiate(bullet, transform.position, transform.rotation);
            GameObject spilit3 = Instantiate(bullet, transform.position, transform.rotation);

            spilit1.transform.Rotate(0f, 0f, 0f);
            spilit2.transform.Rotate(0f, 120, 0f);
            spilit3.transform.Rotate(0f, -120, 0f);
            Destroy(gameObject);
        }
        
    }
}
