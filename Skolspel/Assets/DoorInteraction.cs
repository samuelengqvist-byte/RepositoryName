using UnityEngine;
using UnityEngine.InputSystem;

public class DoorInteraction : MonoBehaviour
{
    [SerializeField] private InputActionReference controls;
    [SerializeField] private float range;
    [SerializeField] private LayerMask mask;
    [SerializeField] private Transform doorTransform;
    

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
                Destroy(hit.transform.gameObject);
                Debug.Log("Träff");
                float rotation = Mathf.Lerp(doorTransform.rotation.y, 90f, .1f);
                Vector3 rotate = new Vector3(0f, rotation, 0f);
                doorTransform.rotation = Quaternion.Euler(rotate);
            }
            else
            {
                Debug.Log("Miss");
            }
        }
    }
}
