using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    int currentDirection = 0;
    Vector3 targetPos;
    private PlayerAnimation playerAnimation;
    private Rigidbody rb;
    [SerializeField]
    float jumpForce;
    public LayerMask groundLayer;
    public bool IsGrounded;
    [SerializeField]
    float distance;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        playerAnimation = GetComponent<PlayerAnimation>();
        targetPos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        IsGround();
        Debug.Log(IsGrounded); 
        Sliding();
        Jump();
        MoveDirection();
    }
    public void Direction(int direction)
    {
        currentDirection += direction;
        currentDirection = Mathf.Clamp(currentDirection, -1, 1);
    }
    public void MoveDirection()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            Direction(-1);
        }
        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            Direction(1);
        }
        targetPos = new Vector3(currentDirection * 2, transform.position.y);
        transform.position = Vector3.Lerp(transform.position, targetPos, 10f * Time.deltaTime);
    }
    public void Sliding()
    {
        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            playerAnimation.SetSlidingAnimation();
        }
    }
    public void Jump()
    {
        if (Input.GetKeyDown(KeyCode.Space) && IsGrounded)
        {
            rb.velocity = new Vector3(rb.velocity.x, jumpForce);
            playerAnimation.SetJumpAnimation();

        }
    }
    public bool IsGround()
    {
        Ray ray = new Ray(transform.position, Vector3.down);
        IsGrounded = Physics.Raycast(ray, distance, groundLayer);
        Debug.DrawRay(transform.position, Vector3.down * distance, Color.red);
        return IsGrounded;
    }
    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, transform.position + Vector3.down * distance);
    }

}
