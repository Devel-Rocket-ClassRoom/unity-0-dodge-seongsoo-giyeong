using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class TargetingBullet : MonoBehaviour
{
    public float speed = 5f;
    private Rigidbody rb;

    public Transform target;

    void Start()
    {
        GameObject go = GameObject.FindWithTag("Player");
        if (go != null)
        {
            target = go.transform;
        }
        rb = GetComponent<Rigidbody>();
        

        Destroy(gameObject, 4f);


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
        
        transform.LookAt(target);
        rb.linearVelocity = transform.forward * speed;
    }
}
