using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerRotation : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 0.5f;
    private Vector2 deltaMouseInput;
    void Start()
    {
        
    }

    void Update()
    {
        deltaMouseInput = Mouse.current.delta.ReadValue();
    }

    void FixedUpdate()
    {
        transform.Rotate(0, deltaMouseInput.x * moveSpeed, 0);
    }
}
