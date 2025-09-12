using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
    [SerializeField] private TextMeshProUGUI score;
    [SerializeField] private TextMeshProUGUI speed;
    [SerializeField] private TextMeshProUGUI coins;
    [SerializeField] private TextMeshProUGUI coins_2;
    [SerializeField] private TextMeshProUGUI score_2;
    [SerializeField] private GameObject gameOverPanel;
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
       gameOverPanel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        score.text = "Score " + GameManager.Instance.GetScore().ToString();
        speed.text = "Speed " + GameManager.Instance.Getspeed().ToString();
        coins.text = "Coins " + GameManager.Instance.GetCoins().ToString();

        

    }
    public void ActiveGameOverPanel()
    {
        gameOverPanel.SetActive(true);
        score_2.text = "Score " + GameManager.Instance.GetScore().ToString();
        coins_2.text = "Coins " + GameManager.Instance.GetCoins().ToString();

    }
    public void DeActiveGameOverPanel()
    {
        gameOverPanel.SetActive(false);
    }
    
}
