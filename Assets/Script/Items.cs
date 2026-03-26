using UnityEngine;

public class Items : MonoBehaviour
{
    public string Name;

    public PlayerController Player;
    void Start()
    {
        Name = gameObject.name;
    }

    void Update()
    {
        Item(Name);
    }

    public void Item(string name)
    {
        if (name == "SpeedUp(Clone)")
        {
            if (Player.isSpeedUp)
            {
                Player.speedUpTime = 0;
            }
            Player.isSpeedUp = true;
            Player.speed = 15f;
            Destroy(gameObject);

        }
        if (name == "Mapclear(Clone)")
        {
            Destroy(gameObject);
            GameObject[] go = GameObject.FindGameObjectsWithTag("Bullet");
            foreach (GameObject go2 in go)
            {
                go2.SetActive(false);
            }
        }

        if (name == "SlowBullet(Clone)")
        {
            if(Player.isbulletSlow)
            {
                Player.bulletSlowTime = 0;
            }
            Player.isbulletSlow = true;
            Destroy(gameObject);


        }
    }
    public void OnTriggerEnter(Collider other)
    {
        Player = other.gameObject.GetComponent<PlayerController>();

    }
}
