using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private InputActionReference controls;
    [SerializeField] private float speed;
    private float currentSpeedX = 0f;
    private float currentSpeedY = 0f;
    void Start()
    {
        
    }

    void Update()
    {
        Vector2 input = controls.action.ReadValue<Vector2>();

        input *= speed * Time.deltaTime;

        currentSpeedX = input.x;
        currentSpeedY = input.y;

        transform.Translate(currentSpeedX, 0, currentSpeedY, Space.Self);
    }
}
