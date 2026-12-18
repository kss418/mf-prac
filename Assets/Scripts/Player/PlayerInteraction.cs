using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    [SerializeField] private InputActionReference clickAction;
    [SerializeField] private float maxDistance = 3f;
    private bool clickRequested;

    void OnEnable()
    {
        clickAction.action.Enable();
    }

    void OnDisable()
    {
        clickAction.action.Disable();
    }

    void Update()
    {
        if (clickAction.action.WasPressedThisFrame())
        {
            clickRequested = true;
        }
    }

    void FixedUpdate()
    {
        if (!clickRequested)
        {
            return;
        }

        clickRequested = false;
        Transform cam = Camera.main.transform;
        if (Physics.Raycast(cam.position, cam.forward, out RaycastHit hit, maxDistance))
        {
            if (!hit.collider.CompareTag("Mineable"))
            {
                return;
            }

            Destroy(hit.collider.gameObject);
        }
    }
}
