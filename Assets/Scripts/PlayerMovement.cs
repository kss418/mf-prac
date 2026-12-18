using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference jumpAction;
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpSpeed = 5f;

    private Rigidbody rb;
    private Vector2 moveInput;
    private bool jumpRequested;

    private void OnEnable()
    {
        moveAction.action.Enable();
        jumpAction.action.Enable();
    }

    private void OnDisable()
    {
        moveAction.action.Disable();
        jumpAction.action.Disable();
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        moveInput = moveAction.action.ReadValue<Vector2>();
        if (jumpAction.action.WasPressedThisFrame())
        {
            jumpRequested = true;
        }
    }

    private void FixedUpdate()
    {
        Vector3 velocity = rb.linearVelocity;
        Vector3 move = transform.right * moveInput.x + transform.forward * moveInput.y;
        velocity.x = move.x * moveSpeed;
        velocity.z = move.z * moveSpeed;

        bool isGrounded = Physics.Raycast(rb.position, Vector3.down, 1.05f);
        if (jumpRequested && isGrounded)
        {
            velocity.y = jumpSpeed;
        }

        jumpRequested = false;
        rb.linearVelocity = velocity;
    }
}
