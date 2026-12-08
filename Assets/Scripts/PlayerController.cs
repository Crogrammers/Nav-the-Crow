using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    // cache variable for rigid body
    // prevent it to get every frame
    private Rigidbody2D rb;

    public float movementSpeed;
    public float sprintSpeed;
    public float jumpSpeed;
    [SerializeField] private BoolSO buildMode, isPaused;
    private bool isGrounded;
    private bool firstJump = true;
    [SerializeField] private float floatVelocity=2;

    // public Collectible cm;
    [SerializeField] private Animator animator;
    [SerializeField] private ParticleSystem featherParticles;
    public Vector3 startPosition;

    private SpriteRenderer spriteRenderer;
    private bool finish = false;

    public float inGroundDumping;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        startPosition = transform.position;
    }

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void LoseMoney(int cost)
    {
        Collectible.coinCount -= cost;
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.R))
        {
            resetCharacter();
        }
        if (!buildMode.boolean && !isPaused.boolean && !finish)
        {
            Move();
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        }
        else
        {
            rb.constraints = RigidbodyConstraints2D.FreezeAll;
        }
    }

    public void resetCharacter()
    {
        var controller = FindAnyObjectByType<LevelUIController>();
        controller.Kill();
        transform.position = startPosition;
    }

    void Move()
    {
        if (Input.GetKey(KeyCode.A))
             rb.linearVelocity = new Vector2(-movementSpeed, rb.linearVelocity.y);
        else if (Input.GetKey(KeyCode.D))
             rb.linearVelocity = new Vector2(movementSpeed, rb.linearVelocity.y);

        float moving = Mathf.Abs(Input.GetAxisRaw("Horizontal"));
        animator.SetFloat("Speed", moving);

        // Jumping
        if ((isGrounded) &&
                 (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.Space)))
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x, jumpSpeed);
            //isGrounded = false;
            /*if (isGrounded)
            {
                isGrounded = false;
                firstJump = true;
            }
            else if (firstJump && !isGrounded)
            {
                firstJump = false;
            }*/
        }
        else if (firstJump &&
                 (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.Space)))
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x, jumpSpeed);
            //isGrounded = false;
            /*if (isGrounded)
            {
                isGrounded = false;
                firstJump = true;
            }
            else if (firstJump && !isGrounded)
            {*/
                firstJump = false;
            //}

            Instantiate(featherParticles, transform.position, Quaternion.identity);
        }

        if (isGrounded)
            rb.linearVelocity = new Vector2(
               rb.linearVelocity.x * inGroundDumping,
               rb.linearVelocity.y);

        if ((Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.Space)) && !isGrounded)
            rb.linearVelocity = new Vector2(
              rb.linearVelocity.x,
              rb.linearVelocity.y + floatVelocity); // todoZ count energy given to the bird

            float moveInput = Input.GetAxisRaw("Horizontal");

        if (moveInput < 0)
        {
            spriteRenderer.flipX = false; // Face right
        }
        else if (moveInput > 0)
        {
            spriteRenderer.flipX = true; // Face left
        }

        // Jump/fall anims
        if (Mathf.Round(rb.linearVelocityY) < -0.1)
        {
            animator.SetBool("IsFalling", true);
            animator.SetBool("IsJumping", false);
        } else if (Mathf.Round(rb.linearVelocityY) > 0.1)
        {
            animator.SetBool("IsFalling", false);
            animator.SetBool("IsJumping", true);
        } else if (Mathf.Round(rb.linearVelocityY) == 0)
        {
            animator.SetBool("IsFalling", false);
            animator.SetBool("IsJumping", false);
        }
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("ground"))
        {
            isGrounded = true;
            firstJump = false;
            animator.SetBool("InAir", false);
        }
        else if (other.gameObject.CompareTag("Build Material"))
        {
            isGrounded = true;
            firstJump = false;
            animator.SetBool("InAir", false);
        }
    }

    void OnCollisionExit2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("ground"))
        {
            isGrounded = false;
            firstJump = true;
            animator.SetBool("InAir", true);

        }
        else if (other.gameObject.CompareTag("Build Material"))
        {
            isGrounded = false;
            firstJump = true;
            animator.SetBool("InAir", true);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.CompareTag("Collectible"))
        {
            Destroy(other.gameObject);
            Collectible.coinCount += 5;
        }
    }

    public void Wallet()
    {
        animator.SetBool("Won", true);
        finish = true;
    }
}
