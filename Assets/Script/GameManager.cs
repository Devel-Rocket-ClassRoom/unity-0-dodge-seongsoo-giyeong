using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public GameObject GameOverText;
    public TextMeshProUGUI timeText;
    public TextMeshProUGUI recordText;
    public TextMeshProUGUI HpText;
    public GameObject playerHp;
    private float surviveTime;
    private bool isGameOver;
    private void Start()
    {
        surviveTime = 0f;
        isGameOver = false;

        GameOverText.SetActive(false);
        playerHp = GameObject.FindWithTag("Player");


    }


    void Update()
    {
        if(isGameOver)
        {

            if (Input.GetKeyDown(KeyCode.R))
            {
                SceneManager.LoadScene("Dodge");
            }
                return;
        }
        surviveTime += Time.deltaTime;
        timeText.text = $"Time: {surviveTime:F1}";
        HpText.text = $"HP : {playerHp.GetComponent<PlayerController>().Health}";
    }

    public void EndGame()
    {
        isGameOver = true;
        GameOverText.SetActive(true);

        float bestRecord = PlayerPrefs.GetFloat("BestTime");

        if (surviveTime > bestRecord)
        {
            bestRecord = surviveTime;
            PlayerPrefs.SetFloat("BestTime", bestRecord);
        }
        {
            
        }
        recordText.text = $"Best Record: {bestRecord}";
        HpText.text = $"HP : {0}";
    }
}
