using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinCollection : MonoBehaviour
{
    [SerializeField]
    List<GameObject> gameObjects;
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    public void ActiveCoins()
    {
        for (int i = 0; i < gameObjects.Count; i++) {
            if (!gameObjects[i].activeInHierarchy)
            {
                gameObjects[i].SetActive(true);
            }
        }
    }
}
