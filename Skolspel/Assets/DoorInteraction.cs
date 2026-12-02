using UnityEngine;
using UnityEngine.InputSystem;

public class DoorInteraction : MonoBehaviour
{
    [SerializeField] private InputActionReference controls;
    [SerializeField] private float range;
    [SerializeField] private LayerMask mask;

    void Start()
    {
        
    }
    void Update()
    {
        bool input = controls.action.WasPressedThisFrame();
        if (input && Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, range, mask))
        {
            Destroy(hit.transform.gameObject);
            Debug.Log("Träff");
        }
    }
}
