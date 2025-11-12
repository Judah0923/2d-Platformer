using UnityEngine;

public class EnemyWalker : MonoBehaviour
{
    private Rigidbody2D myRigidbody;
    [SerializeField]
    private Transform startPos, endPos;
    private bool collison;
    public float speed = 2f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        myRigidbody = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Move();
        ChangeDirection();
    }

    //FUNCTION DEFINITIONS
    void Move()
    {
        myRigidbody.linearVelocity = new Vector2(transform.localScale.x, 0) * speed;
    }
    void ChangeDirection()
    {
        //this monitors the contact between the walker and a layer called Ground. 
        
        collison = Physics2D.Linecast(startPos.position, endPos.position, 1 << LayerMask.NameToLayer("Ground"));

        //if there is no collision between the walker and the ground, then this changes the walker's direction
        if (!collison)
        {
            Vector3 temp = transform.localScale;
            if (temp.x == 1.0)
            {
                temp.x = -1.0f;
            }
            else
            {
                temp.x = 1.0f;
            }
            transform.localScale = temp;
        }
    }
}
