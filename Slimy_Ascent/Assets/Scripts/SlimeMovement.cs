using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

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

    Animator myAnimator;
    CapsuleCollider2D myBodyCollider; 
    bool isAlive = true;
    float loadDelay = 0.5f;
    private SFX sfx;

    void Start()
    {
        myAnimator = GetComponent<Animator>();
        myBodyCollider = GetComponent<CapsuleCollider2D>();
        sfx = GetComponent<SFX>();
    }

    void Update()
    {
        if (!isAlive) {return;}
        rb.velocity = new Vector2(horizontalMovement * movementSpeed, rb.velocity.y);
        Run();
        FlipSprite();
        Die();
    }

    public void Move(InputAction.CallbackContext context)
    {
        horizontalMovement = context.ReadValue<Vector2>().x;

    }

    public void Jump(InputAction.CallbackContext context)
    {
        if (!isAlive) {return;}

        if (myBodyCollider.IsTouchingLayers(LayerMask.GetMask("Ground"))){

            if (context.performed)
            {
                //hold for full power
                rb.velocity = new Vector2(rb.velocity.x, jumpPower);
                sfx.PlayJump();
            }
            else if (context.canceled)
            {
                //tap for bit of power
                rb.velocity = new Vector2(rb.velocity.x, rb.velocity.y*0.5f);
            }

            myAnimator.SetTrigger("Jumped");}

    }

    private void OnDrawGizmosSelected() {

        Gizmos.color = Color.white;
        Gizmos.DrawWireCube(groundCheckPos.position, groundCheckSize);
    }   

    void FlipSprite()
    {
        bool playerHasHorizontalSpeed = Mathf.Abs(rb.velocity.x) > Mathf.Epsilon;

        if (playerHasHorizontalSpeed)
        {
            transform.localScale = new Vector2 (Mathf.Sign(rb.velocity.x), 1f);
        }
    }

    void Run()
    {
        bool playerHasHorizontalSpeed = Mathf.Abs(rb.velocity.x) > Mathf.Epsilon;
        myAnimator.SetBool("isWalking", playerHasHorizontalSpeed);
    }

    void Die() {
        if (!isAlive) return;

        if (myBodyCollider.IsTouchingLayers(LayerMask.GetMask("Water"))) {

            isAlive = false;
            myAnimator.SetBool("Death", true);
            sfx.PlayHitHurt();
            rb.velocity = Vector2.zero;
            rb.isKinematic = true;
            myBodyCollider.enabled = false;

            Invoke("ReloadScene", loadDelay);
        }

    }

    void ReloadScene() {
        SceneManager.LoadScene(0);
    }
}

