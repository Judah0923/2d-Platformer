using UnityEngine;
using UnityEngine.UI;



public class PlayerScript : MonoBehaviour
{
    //Declare Variables
    private Rigidbody2D myRigidbody;
    public Animator myAnimator;
    public float movementSpeed;
    public bool facingRight;
    public Vector3 theScale;
    [SerializeField]
    private Transform[] groundpoints;
    [SerializeField]
    private float groundRadius;
    [SerializeField]
    private LayerMask whatIsGround;
    private bool isGrounded;
    private bool jump;
    [SerializeField]
    private float jumpForce;
    private bool ImAlive;
    public GameObject reset;
    public Slider healthBar;
    public float health = 10f;
    public float healthBurn = 5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        myRigidbody = GetComponent<Rigidbody2D>();
        myAnimator = GetComponent<Animator>();
        ImAlive = true;
        reset.SetActive(false);
        healthBar = GameObject.Find("health slider").GetComponent<Slider>();
        healthBar.minValue = 0f;
        healthBar.maxValue = health;
        healthBar.value = healthBar.maxValue; 
    }

    // Update is called once per frame
    void Update()
    {
        HandleInput();
    }


    void FixedUpdate()
    {
        float horizontal = Input.GetAxis("Horizontal");
        if (ImAlive)
        {
            HandleMovement(horizontal);
            Flip(horizontal);
        }
        isGrounded = IsGrounded();
    }

    //FUNCTION DEFINITIONS 
    private void HandleMovement(float horizontal)
    {
        myRigidbody.linearVelocity = new Vector2(horizontal * movementSpeed, myRigidbody.linearVelocity.y);
        myAnimator.SetFloat("speed", Mathf.Abs(horizontal));
        if (isGrounded && jump)
        {
            isGrounded = false;
            jump = false;
            myRigidbody.AddForce(new Vector2(0, jumpForce));
        }
    }
    private void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            jump = true;
            myAnimator.SetBool("jumping", true);

        }
    }

    private void Flip(float horizontal)
    {
        if (horizontal < 0 && !facingRight || horizontal > 0 && facingRight)
        {
            facingRight = !facingRight;
            theScale = transform.localScale;
            theScale.x *= -1;
            transform.localScale = theScale;
        }
    }
    private bool IsGrounded()
    {
        if (myRigidbody.linearVelocity.y <= 0)
        {
            //if player is not moving vertically, test each of Player's groundPoints for collision with Ground
            foreach (Transform point in groundpoints)
            {
                Collider2D[] colliders = Physics2D.OverlapCircleAll(point.position, groundRadius, whatIsGround);
                for (int i = 0; 1 < colliders.Length; i++)
                {
                    if (colliders[i].gameObject != gameObject)
                    {
                        return true;

                    }
                }
            }
        }
        return false;
    }

    private void OnCollisionEnter2D(Collision2D target)
    {
        if (target.gameObject.tag == "Ground")
        {
            myAnimator.SetBool("jumping", false);
        }
        if (target.gameObject.tag == "deadly")
        {
            ImDead();
        }
        if (target.gameObject.tag == "damage")
                {
            UpdateaHealth();
        }
    }

    void UpdateaHealth()
    {
        if (health > 0)
        {
            health -= healthBurn;
            healthBar.value = health;
        }
        if (health <= 0)
        {
            ImDead();
        }
    }
    void ImDead()
        {
            myAnimator.SetBool("dead", true);
            ImAlive = false;
            reset.SetActive(true);
            healthBar.value = 0;
        }
    
}


