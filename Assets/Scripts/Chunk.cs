using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Chunk : MonoBehaviour
{
    GameObject player;
    
    void Start()
    {
        player = GameObject.FindWithTag("Player");
        
    }
    void Update()
    {

        transform.position += -Vector3.forward * GameManager.Instance.Getspeed() * Time.deltaTime;
        AutoDetive();
    }
    public void AutoDetive()
    {
        if ((player.transform.position.z - transform.position.z) >= 30)
        {
            gameObject.SetActive(false);
        }
    }
}
