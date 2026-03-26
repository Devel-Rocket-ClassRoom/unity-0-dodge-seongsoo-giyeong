using UnityEngine;

public class BigBullet : MonoBehaviour
{
    public float speed = 2f;

    private Rigidbody rb;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.linearVelocity = transform.forward * speed;

        Destroy(gameObject, 4f);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerController player = other.GetComponent<PlayerController>();
            if (player.isHitted == false)
            {
                player.Health -= 2;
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
