using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "UnitConfig", menuName = "Configs/Unit Config")]
public class UnitConfig : ScriptableObject
{
    [Header("Common"), Space]
    [SerializeField] private float health;
    [SerializeField] private float speed;
    [SerializeField] private float sprintMultiplier;
    [SerializeField] private float heightJump;

    public float Health => health;
    public float Speed => speed;
    public float SprintMultiplier => sprintMultiplier;
    public float HeightJump => heightJump;

}
