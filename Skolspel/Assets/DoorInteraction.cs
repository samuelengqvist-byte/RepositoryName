using UnityEngine;
using UnityEngine.InputSystem;

public class DoorInteraction : MonoBehaviour
{
    [SerializeField] private InputActionReference controls;
    [SerializeField] private float range;
    [SerializeField] private LayerMask mask;
    [SerializeField] private Transform doorTransform;
    bool isOpen = false;
    

    void Start()
    {
        
    }
    void Update()
    {
        
        bool input = controls.action.WasPressedThisFrame();
        if (input && Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, range, mask))
        {
            if (hit.transform.CompareTag("button"))
            {
                Debug.Log("Träff");
                Vector3 open = new Vector3(0f, -90f, 0f);
                Vector3 close = new Vector3(0f, 0, 0f);
                if (isOpen == false)
                {
                    doorTransform.rotation = Quaternion.Euler(open);
                    isOpen = true;
                }
                else if (isOpen == true)
                {
                    doorTransform.rotation = Quaternion.Euler(close);
                    isOpen = false;
                }
            }
            else
            {
                Debug.Log("Miss");
            }
        }
    }
}
