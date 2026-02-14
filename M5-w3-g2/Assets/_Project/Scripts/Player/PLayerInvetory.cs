using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.Progress;

public class PLayerInvetory : MonoBehaviour
{
    [SerializeField] private List<SoItem> invetory;
    [SerializeField] UiLoad timeTel;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            UseItem(1);
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            UseItem(2);
        }
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            StartCoroutine(timeTel.WaitFill(() =>
            {
                UseItem(3);
            }));
            Debug.Log("parti");
        }


    }
    private void UseItem(int itemID)
    {
        var item = invetory.Find(t => t.id == itemID);
        if (item == null)
        {
            return;
        }
        //SoItem item = invetory.Find(t => t.id == itemID);
        item.UseItem(gameObject);
        RemoveItem(item);
    }
    public void AddItem(SoItem item)
    {
        invetory.Add(item);
    }
    private void RemoveItem(SoItem item)
    {
        invetory.Remove(item);
    }
}
