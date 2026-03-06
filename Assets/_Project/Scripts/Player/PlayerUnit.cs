using TMPro;
using Unity.Cinemachine;
using UnityEngine;

public class PlayerUnit : Unit
{
    [SerializeField] private CharacterController characterController;
    [SerializeField] private CinemachineCamera camera;

    public CharacterController CharacterController => characterController;
    public CinemachineCamera Camera => camera;
}
