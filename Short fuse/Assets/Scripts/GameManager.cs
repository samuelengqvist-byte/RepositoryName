using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    [SerializeField] private InputActionReference controlsInven;
    [SerializeField] private InputActionReference controlsInter;
    [SerializeField] private Interact playerCamera;
    List<string> inventory = new List<string>();

    void Start()
    {
        
    }

    void Update()
    {
        if (playerCamera.wasHit)
        {
          inventory.Add(playerCamera.name);
        }
    }
}
