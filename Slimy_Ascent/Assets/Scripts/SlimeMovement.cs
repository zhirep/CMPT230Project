using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class SlimeMovement : MonoBehaviour
{
    public SlimeData data;
    public Rigidbody2D rb;

    #region STATE PARAMETERS //State checks
    public bool IsFacingRight { get; private set; }
    public bool isJumping { get; private set; }
    public bool isWallJumping { get; private set; }
    public bool isSliding { get; private set; }
    #endregion

    #region TIMERS
    public float LastOnGroundTime { get; private set; }
    public float LastOnWallTime { get; private set; }
    public float LastOnWallRightTime { get; private set; }
    public float LastOnWallLeftTime { get; private set; }
    #endregion

    #region JUMP PARAMETERS
    private bool _isJumpCut;
    private bool _isJumpFalling;
    private float _wallJumpStartTime;
    private int _lastWallJumpDir;
    #endregion

    #region INPUT PARAMETERS
    private Vector2 _moveInput;
    public float LastPressedJumpTime { get; private set; }
    #endregion
    
    #region CHECK PARAMETERS
    [Header("Checks")]
    public Transform groundCheckPos;
    public Vector2 groundCheckSize = new Vector2(0.5f, 0.5f);
    public Transform frontWallCheckPoint;
    public Transform backWallCheckPoint;
    public Vector2 wallCheckSize = new Vector2(0.5f, 1f);
    public LayerMask groundLayer;
    #endregion

    #region GENERAL PARAMETERS
    Animator myAnimator;
    CapsuleCollider2D myBodyCollider; 
    BoxCollider2D myWallCollider;
    bool isAlive = true;
    float loadDelay = 0.25f;
    //float gravityScaleAtStart;
    private SFX sfx;
    #endregion

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        myAnimator = GetComponent<Animator>();
        myBodyCollider = GetComponent<CapsuleCollider2D>();
        myWallCollider = GetComponent<BoxCollider2D>();
        //gravityScaleAtStart = rb.gravityScale;
        sfx = GetComponent<SFX>();
    }
    void Start()
    {
        SetGravityScale(data.gravityScale);
        IsFacingRight = true;
    }

    void Update()
    {
        #region TIMERS
        LastOnGroundTime -= Time.deltaTime;
        LastOnWallTime -= Time.deltaTime;
        LastOnWallRightTime -= Time.deltaTime;
        LastOnWallLeftTime -= Time.deltaTime;
        LastPressedJumpTime -= Time.deltaTime;
        #endregion

        #region INPUT HANDLER
        _moveInput.x = Input.GetAxisRaw("Horizontal");
        bool isMoving = Mathf.Abs(_moveInput.x) > 0.1f;
        myAnimator.SetBool("isWalking", isMoving);

        _moveInput.y = Input.GetAxisRaw("Vertical");

        if (_moveInput.x != 0)
            CheckDirectionToFace(_moveInput.x > 0);
        if(Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.C) || Input.GetKeyDown(KeyCode.J))
        {
			OnJumpInput();
        }

		if (Input.GetKeyUp(KeyCode.Space) || Input.GetKeyUp(KeyCode.C) || Input.GetKeyUp(KeyCode.J))
		{
			OnJumpUpInput();
		}

        #endregion

        
        #region COLLISION CHECKS
		if (!isJumping)
		{
			//Ground Check
			if (Physics2D.OverlapBox(groundCheckPos.position, groundCheckSize, 0, groundLayer) && !isJumping) //checks if set box overlaps with ground
			{
				LastOnGroundTime = data.coyoteTime; //if so sets the lastGrounded to coyoteTime
                myAnimator.SetBool("Jump", isJumping);
            }		

			//Right Wall Check
			if (((Physics2D.OverlapBox(frontWallCheckPoint.position, wallCheckSize, 0, groundLayer) && IsFacingRight)
					|| (Physics2D.OverlapBox(backWallCheckPoint.position, wallCheckSize, 0, groundLayer) && !IsFacingRight)) && !isWallJumping)
				LastOnWallRightTime = data.coyoteTime;

			//Right Wall Check
			if (((Physics2D.OverlapBox(frontWallCheckPoint.position, wallCheckSize, 0, groundLayer) && !IsFacingRight)
				|| (Physics2D.OverlapBox(backWallCheckPoint.position, wallCheckSize, 0, groundLayer) && IsFacingRight)) && !isWallJumping)
				LastOnWallLeftTime = data.coyoteTime;

			//Two checks needed for both left and right walls since whenever the play turns the wall checkPoints swap sides
			LastOnWallTime = Mathf.Max(LastOnWallLeftTime, LastOnWallRightTime);
		}
		#endregion

        #region JUMP CHECKS
        if (isJumping && rb.velocity.y < 0)
        {
            isJumping = false;
            if (!isWallJumping)
                _isJumpFalling = true;
        }

        if (isWallJumping && Time.time - _wallJumpStartTime > data.wallJumpTime)
            isWallJumping = false;

        if (LastOnGroundTime > 0 && !isJumping && !isWallJumping)
        {
            _isJumpCut = false;
            if (!isJumping)
                _isJumpFalling = false;
        }
        //Jump
		if (CanJump() && LastPressedJumpTime > 0)
		{
			isJumping = true;
			isWallJumping = false;
			_isJumpCut = false;
			_isJumpFalling = false;
			Jump();
		}
		//WALL JUMP
		else if (CanWallJump() && LastPressedJumpTime > 0)
		{
			isWallJumping = true;
			isJumping = false;
			_isJumpCut = false;
			_isJumpFalling = false;
			_wallJumpStartTime = Time.time;
			_lastWallJumpDir = (LastOnWallRightTime > 0) ? -1 : 1;
			
			WallJump(_lastWallJumpDir);
		}

        myAnimator.SetFloat("yvelocity", rb.velocity.y);

        #endregion

        #region SLIDE CHECKS
		if (CanSlide() && ((LastOnWallLeftTime > 0 && _moveInput.x < 0) || (LastOnWallRightTime > 0 && _moveInput.x > 0)))
			isSliding = true;
		else
			isSliding = false;
		#endregion

        #region GRAVITY
		//Higher gravity if we've released the jump input or are falling
		if (isSliding)
		{
            myAnimator.SetBool("sliding", isSliding);
			SetGravityScale(0);
		}
		else if (rb.velocity.y < 0 && _moveInput.y < 0)
		{
			//Much higher gravity if holding down
			SetGravityScale(data.gravityScale * data.fastFallGravityMult);
			//Caps maximum fall speed, so when falling over large distances we don't accelerate to insanely high speeds
			rb.velocity = new Vector2(rb.velocity.x, Mathf.Max(rb.velocity.y, -data.maxFastFallSpeed));
		}
		else if (_isJumpCut)
		{
			//Higher gravity if jump button released
			SetGravityScale(data.gravityScale * data.jumpCutGravityMult);
			rb.velocity = new Vector2(rb.velocity.x, Mathf.Max(rb.velocity.y, -data.maxFallSpeed));
		}
		else if ((isJumping || isWallJumping || _isJumpFalling) && Mathf.Abs(rb.velocity.y) < data.jumpHangTimeThreshold)
		{
			SetGravityScale(data.gravityScale * data.jumpHangGravityMult);
		}
        else if (rb.velocity.y < 0)
		{
			//Higher gravity if falling
			SetGravityScale(data.gravityScale);
			//Caps maximum fall speed, so when falling over large distances we don't accelerate to insanely high speeds
			rb.velocity = new Vector2(rb.velocity.x, Mathf.Max(rb.velocity.y, -data.maxFallSpeed));
		}
		else
		{
			//Default gravity if standing on a platform or moving upwards
			SetGravityScale(data.gravityScale);
            myAnimator.SetBool("sliding", isSliding);
		}
		#endregion

    }

    void FixedUpdate()
    {
        if (isWallJumping)
            Run(data.wallJumpRunLerp);
        else
            Run(1);
        if (isSliding)
            Slide();
        Die();
    }
    //Input System method
    public void JumpInput(InputAction.CallbackContext context)
    {
        if (context.started)
            OnJumpInput();
        else if (context.canceled)
            OnJumpUpInput();
    }

    #region INPUT CALLBACKS
    public void OnJumpInput()
    {
        LastPressedJumpTime = data.jumpInputBufferTime;
    }
    public void OnJumpUpInput()
    {
        if (CanJumpCut() || CanWallJumpCut())
            _isJumpCut = true;
    }
    #endregion
    #region MOVEMENT METHODS
    

    void Turn()
    {
        Vector3 scale = transform.localScale; 
		scale.x *= -1;
		transform.localScale = scale;

		IsFacingRight = !IsFacingRight;
    }

    void Run(float lerpAmount)
    {
        //calculates target speed based on input.
        float targetSpeed = _moveInput.x * data.runMaxSpeed;
        targetSpeed = Mathf.Lerp(rb.velocity.x, targetSpeed, lerpAmount);

        #region Calculate AccelRate
        float accelRate;

        //checks if player is on ground or in air and applies appropriate acceleration rate.
        if (LastOnGroundTime > 0)
            accelRate = (Mathf.Abs(targetSpeed) > 0.01f) ? data.runAccelAmount : data.runDeccelAmount;
        else
            accelRate = (Mathf.Abs(targetSpeed) > 0.01f) ? data.runAccelAmount * data.accelInAir : data.runDeccelAmount * data.deccelInAir;
        #endregion

        //jump implementation here
        #region Add Bonus Jump Apex Acceleration
		//Increase are acceleration and maxSpeed when at the apex of their jump, makes the jump feel a bit more bouncy, responsive and natural
		if ((isJumping || isWallJumping || _isJumpFalling) && Mathf.Abs(rb.velocity.y) < data.jumpHangTimeThreshold)
		{
			accelRate *= data.jumpHangAccelerationMult;
			targetSpeed *= data.jumpHangMaxSpeedMult;
		}
		#endregion

        #region Conserve Momentum
        //keeps momentum if player is moving in desired direction and is not exceeding target speed.
        if(data.doConserveMomentum && Mathf.Abs(rb.velocity.x) > Mathf.Abs(targetSpeed) && Mathf.Sign(rb.velocity.x) == Mathf.Sign(targetSpeed))
        {
            accelRate = 0;
        }
        #endregion

        float speedDif = targetSpeed - rb.velocity.x;

        float movement = speedDif * accelRate;

        rb.AddForce(movement * Vector2.right, ForceMode2D.Force);
    }

    private void Jump()
    {
        LastPressedJumpTime = 0;
        LastOnGroundTime = 0;

        #region Perform Jump
        float force = data.jumpForce;
        if(rb.velocity.y < 0)
            force -= rb.velocity.y;
        rb.AddForce(Vector2.up * force, ForceMode2D.Impulse);
        myAnimator.SetBool("Jump", true);
        sfx.PlayjumpSFX();

        #endregion

    }
    #endregion

    private void WallJump(int dir)
    {
        LastPressedJumpTime = 0;
        LastOnGroundTime = 0;
        LastOnWallRightTime = 0;
        LastOnWallLeftTime = 0;

        #region Perform Wall Jump
        Vector2 force = new Vector2(data.wallJumpForce.x, data.wallJumpForce.y);
        force.x *= dir; //applying force opposite direction of wall

        if (Mathf.Sign(rb.velocity.x) != Mathf.Sign(force.x))
            force.x -= rb.velocity.x;

        if (rb.velocity.y < 0) //checks whether player is falling, if so we subtract the velocity.y (counteracting force of gravity). This ensures the player always reaches our desired jump force or greater
            force.y -= rb.velocity.y;

        rb.AddForce(force, ForceMode2D.Impulse);
        #endregion


    }
    private void Slide()
	{
		//Works the same as the Run but only in the y-axis
		//THis seems to work fine, buit maybe you'll find a better way to implement a slide into this system
		float speedDif = data.slideSpeed - rb.velocity.y;	
		float movement = speedDif * data.slideAccel;
		//So, we clamp the movement here to prevent any over corrections (these aren't noticeable in the Run)
		//The force applied can't be greater than the (negative) speedDifference * by how many times a second FixedUpdate() is called. For more info research how force are applied to rigidbodies.
		movement = Mathf.Clamp(movement, -Mathf.Abs(speedDif)  * (1 / Time.fixedDeltaTime), Mathf.Abs(speedDif) * (1 / Time.fixedDeltaTime));

		rb.AddForce(movement * Vector2.up);
	}

    #region GENERAL METHODS
    void Die()
    {
        if (!isAlive) return;

        if (myBodyCollider.IsTouchingLayers(LayerMask.GetMask("Water")))
        {
            isAlive = false;
            myAnimator.SetBool("Death", true);
            sfx.PlaydeathSFX();
            rb.velocity = Vector2.zero;
            rb.isKinematic = true;
            myBodyCollider.enabled = false;

            Invoke("Respawn", loadDelay);
        }
    }

    void Respawn()
    {
        transform.position = data.spawnPoint;
        rb.isKinematic = false;
        myBodyCollider.enabled = true;
        isAlive = true;
        myAnimator.SetBool("Death", false);
    }

    public void SetGravityScale(float scale)
    {
        rb.gravityScale = scale;
    }

    #endregion
    

    #region CHECK METHODS
    public void CheckDirectionToFace(bool isMovingRight)
	{
		if (isMovingRight != IsFacingRight)
			Turn();
	}
    private bool CanJump() 
    {
        return LastOnGroundTime > 0 && !isJumping;
    }
    private bool CanWallJumpCut()
	{
		return isWallJumping && rb.velocity.y > 0;
	}
    private bool CanWallJump()
    {
        return LastPressedJumpTime > 0 && LastOnWallTime > 0 && LastOnGroundTime <= 0 && (!isWallJumping || 
            (LastOnWallRightTime > 0 && _lastWallJumpDir == 1) || (LastOnWallLeftTime > 0 && _lastWallJumpDir == -1));
    }
    private bool CanJumpCut()
    {
        return isJumping && rb.velocity.y > 0;
    }
    private bool CanSlide()
    {
        if (myWallCollider.IsTouchingLayers(LayerMask.GetMask("Wall"))){
            return true;
        } else {
            return false;
        }
    }
    private void OnDrawGizmosSelected() {

        Gizmos.color = Color.white;
        Gizmos.DrawWireCube(groundCheckPos.position, groundCheckSize);
        Gizmos.color = Color.blue;
        Gizmos.DrawWireCube(frontWallCheckPoint.position, wallCheckSize);
        Gizmos.DrawWireCube(backWallCheckPoint.position, wallCheckSize);
    }   
    #endregion

    
    void ReloadScene() {
        SceneManager.LoadScene(0);
    }
}

