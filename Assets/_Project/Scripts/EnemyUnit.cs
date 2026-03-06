using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class EnemyUnit : Unit
{
    [SerializeField] private List<GameObject> dropList;

    public List<GameObject> DropList => dropList;
}
