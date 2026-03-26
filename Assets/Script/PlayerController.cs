using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 8f;
    private Rigidbody rigidBody;
    public int Health = 3;
    public bool isSpeedUp;
    public bool isbulletSlow;
    public bool isMapCleared;
    public bool isHitted;
    public GameManager gameManager;
    public float blinkTimer = 0f;
    private float immunTime;
    public float speedUpTime;
    public float bulletSlowTime;
    void Start()
    {
        rigidBody = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 direction = new Vector3(h, 0f, v);
        direction = Vector3.ClampMagnitude(direction, 1f);
        rigidBody.linearVelocity = direction * speed;
        Item();
        Hit();
        
    }

    
   
    public void Hit()
    {
        if (isHitted)
        {
            if (blinkTimer >= 0.2f)
            {
                GetComponent<MeshRenderer>().enabled =
                    !GetComponent<MeshRenderer>().enabled;

                blinkTimer = 0f;
            }
            immunTime += Time.deltaTime;
            if (immunTime > 2)
            {
                immunTime = 0;
                isHitted = false;
                GetComponent<MeshRenderer>().enabled = true;
            }
        }
        blinkTimer += Time.deltaTime;
    }
    public void Item()
    {
        if(isSpeedUp)
        {
            speedUpTime += Time.deltaTime;
            if (speedUpTime >= 3)
            {
                isSpeedUp = false;
                speedUpTime = 0;
            }
        }
        
        if (isbulletSlow)
        {
            GameObject[] go = GameObject.FindGameObjectsWithTag("Bullet");
            foreach (GameObject go2 in go)
            {
                go2.GetComponent<Bullet>().speed = 3f;
            }
            bulletSlowTime += Time.deltaTime;
            if (bulletSlowTime >= 3)
            {
                isbulletSlow = false;
                bulletSlowTime = 0;
            }
        }
    }
    public void Die()
    {
        gameObject.SetActive(false);

        gameManager.EndGame();

    }
}
