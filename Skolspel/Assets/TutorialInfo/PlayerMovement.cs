using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private InputActionReference controls;
    [SerializeField] private CharacterController characterController;
    [SerializeField] private float speed;
    void Start()
    {
        
    }
    void Update()
    {
        Vector2 input = controls.action.ReadValue<Vector2>();
        Vector3 move = transform.forward * input.y + transform.right * input.x;

        characterController.Move(speed * Time.deltaTime * move);
    }
}
