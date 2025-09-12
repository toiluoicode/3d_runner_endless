using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    int speed;
    int score;
    public int coins;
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
        DontDestroyOnLoad(this);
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
    public float GetScore()
    {
        return score;
    }
    public float Getspeed()
    {
        return speed;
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
            maxCore = data.GetHightScore();

        }
        else
        {
            maxCore = 0;
        }
    }
    public void GiveCoin()
    {
        coins += 1;
    }
    public int GetCoins()
    {
        return coins;
    }

}
