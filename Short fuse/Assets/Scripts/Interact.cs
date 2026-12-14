using UnityEngine;
using UnityEngine.InputSystem;

public class Interact : MonoBehaviour
{
    [SerializeField] private InputActionReference controls;
    [SerializeField] private float range;
    [SerializeField] private LayerMask mask;
    public bool wasHit = false;
    void Start()
    {
        
    }

    void Update()
    {
        bool input = controls.action.WasPressedThisFrame();
        if(input && Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, range, mask))
        {
            Destroy(hit.transform.gameObject);
            wasHit = true;
            string name = hit.transform.gameObject.name;
            Debug.Log(name);
        }
        else if (input)
        {
            wasHit = false;
        }
    }
}
