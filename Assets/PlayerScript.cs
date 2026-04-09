using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerScript : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpHeight = 5f;
    public GroundCheck gc;

    private Rigidbody2D rb;
    private PlayerInput input;
    private InputAction move;
    private InputAction jump;

    private Vector2 movDir;



    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        input = GetComponent<PlayerInput>();
        move = input.actions.FindAction("Move");
        jump = input.actions.FindAction("Jump");
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        jump.started += Jump;
    }

    private void Jump(InputAction.CallbackContext obj)
    {
        if (gc.isGrounded)
        {
            print("Jump!");
            rb.linearVelocityY = jumpHeight;
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        movDir = move.ReadValue<Vector2>();
    }

    private void FixedUpdate()
    {
        rb.linearVelocityX = movDir.x * moveSpeed;
    }
}
