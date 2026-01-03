using UnityEngine;
using UnityEngine.InputSystem;

public class Interactor : MonoBehaviour
{
    [SerializeField] float maxInteractingDistance = 5;
    [SerializeField] float interactingRadius = 1;

    LayerMask layerMask;
    Transform cameraTransform;
    InputAction interactAction;

    Vector3 origin;
    Vector3 direction;
    Vector3 hitPosition;
    float hitDistance;

    [HideInInspector] public Interactable interactableTarget;

    Character character;
    void Start()
    {
        cameraTransform = Camera.main.transform;
        layerMask = LayerMask.GetMask("Interactable");

        interactAction = GetComponent<PlayerInput>().actions["Interact"];
        interactAction.performed += Interact;

        TryGetComponent<Character>(out character);

    }

    void Update()
    {
        direction = cameraTransform.forward;
        origin = cameraTransform.position;
        RaycastHit hit;

        if (Physics.SphereCast(origin, interactingRadius, direction, out hit, maxInteractingDistance, layerMask))
        {
            Vector3 a = hit.point;
            
            hitPosition = hit.point;
            hitDistance = hit.distance;
            if (hit.transform.TryGetComponent<Interactable>(out interactableTarget))
            {
                if (Vector3.Distance(interactableTarget.transform.position,gameObject.transform.position)<= interactableTarget.interactionDistance)
                {
                    interactableTarget.TargetOn();
                }
            }
            
        }
        else if (interactableTarget)
        {
            interactableTarget.TargetOff();
            interactableTarget = null;
        }
    }
    private void Interact(InputAction.CallbackContext obj)
    {
        if (interactableTarget != null)
        {
            if (Vector3.Distance(transform.position, interactableTarget.transform.position) <= interactableTarget.interactionDistance)
            {
                if (character != null)
                { 
                    interactableTarget.Interact(character);
                }
            }
        }
        else
        {
            print("nothing to interact!");
        }
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawLine(origin, origin + direction * hitDistance);
        Gizmos.DrawWireSphere(hitPosition, interactingRadius);
    }
    private void OnDestroy()
    {
        interactAction.performed -= Interact;
    }
}
