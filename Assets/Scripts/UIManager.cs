using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; set; }
    [SerializeField] private TextMeshProUGUI score;
    [SerializeField] private TextMeshProUGUI speed;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        score.text = GameManager.Instance.GetScore().ToString();
        speed.text = GameManager.Instance.Getspeed().ToString();
    }
}
