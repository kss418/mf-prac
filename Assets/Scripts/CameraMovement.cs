using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 0.5f;
    private Vector2 delta;
    void Start()
    {
        
    }

    void Update()
    {
        delta = Mouse.current.delta.ReadValue();
    }

    void FixedUpdate()
    {
        float currentX = Mathf.DeltaAngle(0f, transform.localEulerAngles.x);
        float nextX = Mathf.Clamp(currentX - moveSpeed * delta.y, -85f, 85f);
        transform.localEulerAngles = new Vector3(nextX, 0f, 0f); 
    }
}
