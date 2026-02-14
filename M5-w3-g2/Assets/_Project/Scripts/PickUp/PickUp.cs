using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.Progress;

public class PickUp : MonoBehaviour
{
    [SerializeField] private SoItem item;
    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<PLayerInvetory>(out var pLayer))
        {
            pLayer.AddItem(item);
            Destroy(gameObject);
        }
    }
}
