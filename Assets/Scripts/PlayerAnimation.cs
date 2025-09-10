using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    private Animator animator;
    void Awake()
    {
        animator = GetComponentInChildren<Animator>();
    }
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    public void SetSlidingAnimation()
    {
        animator.SetTrigger("Sliding");
    }
    public void SetJumpAnimation()
    {
        animator.SetTrigger("Jump");

    }
}
