using UnityEngine;

public abstract class Unit : MonoBehaviour
{
    [SerializeField] private UnitConfig config;
    public UnitConfig Config => config;
}
