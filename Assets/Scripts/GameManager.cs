using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;

using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    int speed;
    int score;
    int coins;
    int maxCore;
    bool gameOver;
    private string path;
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
    void Start()
    {
        coins = 0;
        speed = 4;
        gameOver = false;
        score = 0;
        path = Application.persistentDataPath + "/save.json";
        LoadGame();
        StartCoroutine(Score());
    }
    public void Update()
    {

    }
  
    IEnumerator Score()
    {
        while (!gameOver)
        {
            score += speed;
            yield return new WaitForSeconds(1f);
        }

    }
    public void GameOver()
    {

        Time.timeScale = 0;
        gameOver = true;
        UIManager.Instance.ActiveGameOverPanel();
        if (score > maxCore)
        {
            maxCore = score;
            SaveGame();

        }
    }
    public void SaveGame()
    {
        SaveData data = new SaveData();
        data.SetHightScore(maxCore);
        data.SetCoins(coins);
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(path, json);
    }
    public void LoadGame()
    {
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            SaveData data = JsonUtility.FromJson<SaveData>(json);
            Debug.Log(data);
            maxCore = data.GetHightScore();
        }
        else
        {
            maxCore = 0;
        }
    }
    public void PlayerAgain()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        UIManager.Instance.DeActiveGameOverPanel();
        Time.timeScale = 1;
       
    }
    public void QuitGame()
    {
        Application.Quit();
    }

    /// <summary>
    ///  Getter and Setter
    /// </summary>
    public void GiveCoin()
    {
        coins += 1;
    }
    public int GetCoins()
    {
        return coins;
    }
      public float GetScore()
    {
        return score;
    }
    public float Getspeed()
    {
        return speed;
    }
}
