using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    [SerializeField]private List<Item> pouch = new List<Item>();

    public void Open()
    {

    }
    public void AddToPouch(Item item)
    {
        pouch.Add(item);
        item.gameObject.SetActive(false);
    }    
}
