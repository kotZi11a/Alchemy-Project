using JetBrains.Annotations;
using UnityEngine;

public interface IMovable
{
    public void Move();
}
public interface IFlying: IMovable
{
    public void Fly(); 
}

public interface ISwimmable: IMovable
{
    public void Swim();
}

