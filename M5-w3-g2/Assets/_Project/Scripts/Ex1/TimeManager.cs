using System.Collections;
using TMPro;
using UnityEngine;

public class TimeManager : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI textTimer;
    public bool hasFinish;
    public IEnumerator Timer(int seconds)
    {
        for (int i = seconds; i >=1; i--)
        {
            textTimer.SetText($"ChangeColor in: {i}");
            yield return new WaitForSeconds(1f);
        }
        textTimer.SetText($"ChangeColor in:");
        hasFinish = true;
    }
}
