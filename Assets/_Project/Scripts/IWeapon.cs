using UnityEngine;

public interface IWeapon
{
    float Damage { get; }
    void Attack(IAttackable target);
}
