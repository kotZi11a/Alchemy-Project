using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerUnit))]
public class PlayerMovement : MonoBehaviour, IMovable
{
    [SerializeField] private PlayerUnit _playerUnit;
    private CharacterController _characterController => _playerUnit.CharacterController;
    private CinemachineCamera _camera => _playerUnit.Camera;

    private float _characterSpeed;
    private float _sprintMultiplier;
    private float _heightJump;

    private float _characterVerticalSpeed;
    [SerializeField] private float _gravityForce = 10f; // Сделать гравитацию в отдельном скрипте

    

    private Vector3 _moveDirection;
    private Vector2 _moveKeyOrientation;
    
    private void Awake()
    {
        if (_playerUnit == null)
            _playerUnit = GetComponent<PlayerUnit>();

        if (_playerUnit?.Config == null)
        {
            Debug.LogError("PlayerMovement: Config is missing!");
            enabled = false;
            return;
        }
        Initialize();
        _characterVerticalSpeed = 0;
    }

    private void Update()
    {
        GraviryHandling();
        Move();
    }

    public void Move()
    {
        _moveDirection = (GetForward() * _moveKeyOrientation.y + GetRight() * _moveKeyOrientation.x) * _characterSpeed;
        _moveDirection.y = _characterVerticalSpeed;
        _characterController.Move(_moveDirection * Time.deltaTime);
    }

    public void OnMove(InputValue val)
    {
        _moveKeyOrientation = val.Get<Vector2>();
        
    }
    public void OnSprint(InputValue val)
    {
        if (val.Get<float>() > 0.5)
            _characterSpeed *= _sprintMultiplier;
        else
            _characterSpeed /= _sprintMultiplier;
    }
    public void OnJump()
    {
        if (_characterController.isGrounded)
        {
            _characterVerticalSpeed = Mathf.Sqrt(2 * _gravityForce * _heightJump);
        }
        
    }

    private void GraviryHandling()
    {
        if (!_characterController.isGrounded)
            _characterVerticalSpeed -= _gravityForce * Time.deltaTime;

    }

    private void Initialize()
    {
        _characterSpeed = _playerUnit.Config.Speed;
        _sprintMultiplier = _playerUnit.Config.SprintMultiplier;
        _heightJump = _playerUnit.Config.HeightJump;
    }
    private Vector3 GetForward()
    {
        Vector3 forward = _camera.transform.forward;
        forward.y = 0f;
        return forward.normalized;
    }
    private Vector3 GetRight()
    {
        Vector3 right = _camera.transform.right;
        right.y = 0f;
        return right.normalized;
    }
}
