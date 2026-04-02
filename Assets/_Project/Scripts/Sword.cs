using UnityEngine;

public class Sword : Item, IWeapon
{
    public WeaponData WeaponData => Data as WeaponData;

    public float Damage => WeaponData != null ? WeaponData.Damage : 0f;

    public override Sprite InventorySprite => WeaponData != null ? WeaponData.InventorySprite : base.InventorySprite;

    public void Attack(IAttackable target)
    {
        target?.TakeDamage(Damage);
    }

}
