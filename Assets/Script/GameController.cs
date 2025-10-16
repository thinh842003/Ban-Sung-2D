using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    public GameObject Enemy;
    
    public float spawnTime;
    
    float temp_spawnTime;
    
    int Score;
    
    bool isGameover;

    UIManager temp_UI;
    // Start is called before the first frame update
    void Start()
    {
        temp_spawnTime = 0;
        temp_UI = FindObjectOfType<UIManager>();
        temp_UI.SetScoreText("Score: " + Score);
    }

    // Update is called once per frame
    void Update()
    {
        if (isGameover)
        {
            temp_spawnTime = 0;
            temp_UI.ShowGameover(true);
            return;
        }

        temp_spawnTime -= Time.deltaTime;

        if(temp_spawnTime <= 0 )
        {
            CreateEnemy();
            temp_spawnTime = spawnTime;
        }
    }

    public void RePlay()
    {
        SceneManager.LoadScene("GamePlay");
    }

    public void CreateEnemy()
    {
        float RandomPosXOfEnemy = Random.Range(-9.3f, 8.5f);

        Vector2 spawnPos = new Vector2(RandomPosXOfEnemy, 7f);

        if(Enemy)
            Instantiate(Enemy, spawnPos, Quaternion.identity);
    }

    public void SetScore(int score)
    {
        Score = score;
    }

    public int GetScore()
    {
        return Score;
    }

    public void IncrementScore()
    {
        if (isGameover)
        {
            return;
        }

        Score++;
        temp_UI.SetScoreText("Score: " +  Score);
    }

    public void SetGameover(bool gameover)
    {
        isGameover = gameover;
    }

    public bool GetGameover()
    {
        return isGameover;
    }
}
