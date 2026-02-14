using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UiLoad : MonoBehaviour
{
    [SerializeField] private Image loadTel;

    public void FillTeleport(float amountFill)
    {
        loadTel.fillAmount = amountFill;
    }

    public IEnumerator WaitFill(Action callback)
    {
        float fillAmount = 0;
        while (fillAmount<=1)
        {
            FillTeleport(fillAmount);
            fillAmount += 0.2f;
            yield return new WaitForSeconds(0.5f);     
        }
        callback?.Invoke();
    }
}
