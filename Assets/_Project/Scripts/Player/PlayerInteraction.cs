using Unity.Cinemachine;
using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    [SerializeField] private PlayerUnit _playerUnit;
    private CinemachineCamera _camera => _playerUnit.Camera;

    [SerializeField] private float _interactDistance = 3f;
    IInteractable _currentInteractObject;
    private Ray _ray;
    private RaycastHit _hit;

    private void Awake()
    {
        if (_playerUnit == null)
        {
            _playerUnit = GetComponent<PlayerUnit>();
        }
    }
    void Update()
    {
        _ray.origin = _camera.transform.position;
        _ray.direction = _camera.transform.forward;

        if (Physics.Raycast(_ray, out _hit, _interactDistance))
        {
            _currentInteractObject = _hit.collider.GetComponent<IInteractable>();
            if ( _currentInteractObject != null )
            {

            }
        }
        
    }
    private void OnInteract()
    {
        _currentInteractObject.Interact();
    }
}
