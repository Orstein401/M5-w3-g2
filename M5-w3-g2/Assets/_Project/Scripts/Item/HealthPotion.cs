using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[CreateAssetMenu(menuName ="ItemGame/Potion/HealthPotion")]
public class HealthPotion : SoItem
{
    [SerializeField] private float amountCure;
    public override void UseItem(GameObject player)
    {
        if (player.TryGetComponent<LifeController>(out var life))
        {
            life.AddHp(amountCure);
        }
    }
}
