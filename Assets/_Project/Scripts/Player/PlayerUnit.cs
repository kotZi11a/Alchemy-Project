using TMPro;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerUnit : Unit
{
    [SerializeField] private CharacterController characterController;
    [SerializeField] private PlayerInput playerInput;
    [SerializeField] private CinemachineCamera camera;
    [SerializeField] private Inventory inventory;

    private void Awake()
    {
        if (characterController == null) characterController = GetComponent<CharacterController>();
        if (playerInput == null) playerInput = GetComponent<PlayerInput>();
        if (camera == null) camera = GetComponent<CinemachineCamera>();
        if (inventory == null) inventory = GetComponent<Inventory>();
        
    }
    public CharacterController CharacterController => characterController;
    public PlayerInput PlayerInput => playerInput;
    public CinemachineCamera Camera => camera;
    public Inventory Inventory => inventory;
}
