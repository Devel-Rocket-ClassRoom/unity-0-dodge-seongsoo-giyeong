using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 5f;

    private Rigidbody rb;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.linearVelocity = transform.forward * speed;

        Destroy(gameObject, 3f);
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            PlayerController player = other.GetComponent<PlayerController>();
            if(player.isHitted == false)
            {
                player.Health -= 1;
                player.isHitted = true;
                Debug.Log("Ãæµ¹");
            }
            
            if (player.Health <= 0)
            {
                player.Die();
            }
            
        }
    }

}
