using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimationEvent : MonoBehaviour
{
    [SerializeField] public CapsuleCollider playerCollider;
    public void SetHeiCollider(float height)
    {
        playerCollider.height = height;
    }
   
}
