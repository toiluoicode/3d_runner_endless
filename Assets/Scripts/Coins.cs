using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Coins : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {

    }

    
    void Update()
    {

    }
    void OnTriggerEnter(Collider other)
    {
        Debug.Log("va cham");
        if (other.CompareTag("Player"))
        {
            Debug.Log("+1");
            gameObject.SetActive(false);
        }
    }
}
