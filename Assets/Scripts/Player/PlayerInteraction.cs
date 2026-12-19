using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    [SerializeField] private InputActionReference breakAction;
    [SerializeField] private InputActionReference placeAction;
    [SerializeField] private GameObject blockPrefab;
    [SerializeField] private float maxDistance = 3f;
    private bool breakRequested;
    private bool placeRequested;

    void OnEnable()
    {
        breakAction.action.Enable();
        placeAction.action.Enable();
    }

    void OnDisable()
    {
        breakAction.action.Disable();
        placeAction.action.Disable();
    }

    void Update()
    {
        if (breakAction.action.WasPressedThisFrame())
            breakRequested = true;

        if (placeAction.action.WasPressedThisFrame())
            placeRequested = true;
    }

    void FixedUpdate()
    {
        if (!breakRequested && !placeRequested)
            return;

        Transform cam = Camera.main.transform;
        if (Physics.Raycast(cam.position, cam.forward, out RaycastHit hit, maxDistance))
        {
            if (breakRequested)
                BreakBlock(hit);

            if (placeRequested)
                PlaceBlock(hit);
        }

        placeRequested = false;
        breakRequested = false;
    }

    void BreakBlock(RaycastHit hit)
    {
        if (!hit.collider.CompareTag("Mineable"))
        {
            return;
        }

        Destroy(hit.collider.gameObject);
    }

    void PlaceBlock(RaycastHit hit)
    {
        Vector3 point = hit.point + hit.normal * 0.01f;
        Vector3 position = new Vector3(
            Mathf.Floor(point.x) + 0.5f,
            Mathf.Floor(point.y) + 0.5f,
            Mathf.Floor(point.z) + 0.5f
        );

        if (Physics.CheckBox(position, Vector3.one * 0.49f))
            return;

        Instantiate(blockPrefab, position, Quaternion.identity);
    }
}
