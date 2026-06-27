using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Raycast Settings")]
    [SerializeField] private Transform _raycastOrigin;
    [SerializeField] private float _rayRange = 2.5f;
    [SerializeField] private Color _debugRayColor = Color.red;

    private IInteractable _currentInteractable;

    void Update()
    {
        PerformRaycast();
        HandleInteractionInput();
    }

    /// <summary>
    /// It detects interactive objects by casting a ray forward and manages enter/exit events based on the gaze state
    /// </summary>
    void PerformRaycast()
    {
        if (_raycastOrigin == null) return;

        Vector3 origin = _raycastOrigin.position;
        Vector3 direction = _raycastOrigin.forward;

        // For Editor testing
        Debug.DrawRay(origin, direction * _rayRange, _debugRayColor);

        RaycastHit hit;
        IInteractable hitInteractable = null;

        if (Physics.Raycast(origin, direction, out hit, _rayRange))
        {
            hit.collider.TryGetComponent(out hitInteractable);
        }

        // If the object being viewed has changed 
        if (hitInteractable != _currentInteractable)
        {
            // Exited the old object
            if (_currentInteractable != null)
            {
                _currentInteractable.OutInteract();
            }

            // Entered the new object 
            if (hitInteractable != null)
            {
                hitInteractable.GetInteract();
            }

            _currentInteractable = hitInteractable;
        }
    }

    private void HandleInteractionInput()
    {
        if (Input.GetKeyDown(KeyCode.E) && _currentInteractable != null)
        {
            _currentInteractable.Interact();
        }
    }

    void OnDisable()
    {
        
        if (_currentInteractable != null)
        {
            _currentInteractable.OutInteract();
            _currentInteractable = null;
        }
    }
}