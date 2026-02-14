using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LifeController : MonoBehaviour
{
    [SerializeField] private float MaxHp;
    [SerializeField] private float currentHp;

    [SerializeField] private UiLife uiLife;

    private void Awake()
    {
        uiLife.FillLife(MaxHp,currentHp);
    }
    public void AddHp(float amount)
    {
        currentHp = Mathf.Clamp(amount + currentHp, currentHp, MaxHp);
        uiLife.FillLife(MaxHp,currentHp);
    }

    public void RemoveHp(float amount)
    {
        currentHp = Mathf.Clamp(currentHp - amount, 0, currentHp);
        uiLife.FillLife(MaxHp, currentHp);
    }
}
