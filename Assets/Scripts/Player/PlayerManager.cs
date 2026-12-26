using System;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{   
    [SerializeField] private HotbarRenderer hotbarRenderer;
    private Inventory inventory = new();

    void Awake()
    {
        hotbarRenderer.Initialize(inventory);
    }
}
