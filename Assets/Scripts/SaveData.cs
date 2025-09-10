using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[System.Serializable]
public class SaveData : MonoBehaviour
{
    private int highScore;
    public int GetHightScore()
    {
        return highScore;
    }
     public void SetHightScore(int maxCore)
    {
        highScore = maxCore;
    }
}
