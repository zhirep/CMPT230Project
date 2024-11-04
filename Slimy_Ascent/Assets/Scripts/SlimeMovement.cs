using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class SlimeMovement : MonoBehaviour
{
    public Rigidbody2D rb;
    [Header("Movement")]
    public float movementSpeed = 5f;
    float horizontalMovement;

    [Header("Jump")]
    public float jumpPower = 10f;
    
    [Header("Ground Check")]
    public Transform groundCheckPos;
    public Vector2 groundCheckSize = new Vector2(0.5f, 0.5f);
    public LayerMask groundLayer;

    void Start()
    {

    }

    void Update()
    {
        rb.velocity = new Vector2(horizontalMovement * movementSpeed, rb.velocity.y);
    }

    public void Move(InputAction.CallbackContext context)
    {
        horizontalMovement = context.ReadValue<Vector2>().x;

    }

    public void Jump(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            //hold for full power
            rb.velocity = new Vector2(rb.velocity.x, jumpPower);
        }
        else if (context.canceled)
        {
            //tap for bit of power
            rb.velocity = new Vector2(rb.velocity.x, rb.velocity.y*0.5f);
        }

    }

    private void OnDrawGizmosSelected() {

        Gizmos.color = Color.white;
        Gizmos.DrawWireCube(groundCheckPos.position, groundCheckSize);
    }   
}

