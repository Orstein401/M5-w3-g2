using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public abstract class SoItem : ScriptableObject
{
    [SerializeField] public int id;
    [SerializeField] public string nameItem;
    [SerializeField] public string description;
    [SerializeField] public float price;

    public abstract void UseItem(GameObject player);
    public void DescriptionItem()
    {
        Debug.Log(description);
    }
}
