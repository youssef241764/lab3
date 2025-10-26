using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed; 
    public float jumpHeight;
    public KeyCode Spacebar; 
    public KeyCode L; 
    public KeyCode R;

    public Transform groundCheck; // invisible point to check if player is touching the ground
    public float groundCheckRadius; // size of the circle around player's feet
    public LayerMask whatIsGround; // defines what is considered ground
    private bool grounded; // is the character standing on solid ground?

    void Start()
    {
        // left empty as per lab instructions
    }

    void Update()
    {
        // jump only if grounded
        if (Input.GetKeyDown(Spacebar) && grounded)
        {
            Jump();
        }

        // move left
        if (Input.GetKey(L))
        {
            GetComponent<Rigidbody2D>().velocity = new Vector2(-moveSpeed, GetComponent<Rigidbody2D>().velocity.y);

            if (GetComponent<SpriteRenderer>() != null)
            {
                GetComponent<SpriteRenderer>().flipX = true;
            }
        }

        // move right
        if (Input.GetKey(R))
        {
            GetComponent<Rigidbody2D>().velocity = new Vector2(moveSpeed, GetComponent<Rigidbody2D>().velocity.y);

            if (GetComponent<SpriteRenderer>() != null)
            {
                GetComponent<SpriteRenderer>().flipX = false;
            }
        }
    }

    void FixedUpdate()
    {
        // check if player is touching the ground
        grounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, whatIsGround);
    }

    void Jump()
    {
        GetComponent<Rigidbody2D>().velocity = new Vector2(GetComponent<Rigidbody2D>().velocity.x, jumpHeight);
    }
}
