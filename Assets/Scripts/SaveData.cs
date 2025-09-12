using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[System.Serializable]
public class SaveData : MonoBehaviour
{
    private int highScore;
    private int coins;
    public int GetHightScore()
    {
        return highScore;
    }
    public void SetHightScore(int maxCore)
    {
        highScore = maxCore;
    }
    public int GetScore()
    {
        return coins;
    }
    public void SetCoins(int coins)
    {
        this.coins = coins;
    }
}
