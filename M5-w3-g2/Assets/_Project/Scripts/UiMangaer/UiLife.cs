using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UiLife : MonoBehaviour
{
    [SerializeField] private Image lifeInScreen;

   public void FillLife(float maxHp, float currentHp)
    {
        lifeInScreen.fillAmount = currentHp/maxHp;
    }
}
