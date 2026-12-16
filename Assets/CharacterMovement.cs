using UnityEngine;


public class CharacterMovement : MonoBehaviour
{
    public Rigidbody2D rb;

    public float moveSpeed = 8f;
    public float jumpForce = 4f;

    public bool isGrounded = false;
    public Vector2 moveInputDir;

    public Transform GroundChecker;

    int terrainLayerMask;

    //Audio
    public AudioSource jumpAudioSource;
    public AudioSource runAudioSource;

    public bool isJumpRequested = false;

    void Start()
    {
        terrainLayerMask = LayerMask.GetMask("Terrain");
        animator=GetComponent<Animator>();
            
    }


    //Animation 
    public SpriteRenderer SpriteRenderer;//Set it in the inspector
    public Animator animator;


    void Update()
    {

        //flip based  on movement direction
        if (moveInputDir.x<0)
        {
            SpriteRenderer.flipX = true;
        }
        else if (moveInputDir.x>0) 
        {
            SpriteRenderer.flipX=false;
        }



        if(animator)
        {

            if(isGrounded)
            {
                if (moveInputDir.x != 0)
                {
                    animator.Play("Run");
                }
                else
                {
                    animator.Play("Idle");
                }
            }  
            else
            {
                animator.Play("Jump");
            }
                

        }


        //Want run audio to play when
        if (moveInputDir.x != 0 && isGrounded) // we are trying to walk and on ground
        {
            if (runAudioSource) // The AudioSource reference is not null
            {
                if(!runAudioSource.isPlaying) //  its NOT already playing,
                {
                  runAudioSource.Play();
                }
            }    
        }
        rb.linearVelocityX = moveInputDir.x * moveSpeed;

        if (isJumpRequested)
        {
            Jump();
        }

        // Checks if the character is touching the ground
        Collider2D groundCollision = Physics2D.OverlapCircle(
            GroundChecker.position,
            0.2f,
            terrainLayerMask
        );

        isGrounded = groundCollision != null;
    }

    public void Jump()
    {
        if (isGrounded)
        {
            if(jumpAudioSource) // Check if not null
            {
                jumpAudioSource.Play();
            }
            rb.linearVelocityY = jumpForce;
            isJumpRequested = false;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Terrain"))
        {
            isGrounded = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Terrain"))
        {
            isGrounded = false;
        }
    }
}