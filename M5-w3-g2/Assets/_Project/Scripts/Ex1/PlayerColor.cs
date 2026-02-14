using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerColor : MonoBehaviour
{
    [SerializeField] TimeManager timeManager;
    [SerializeField] int seconds;

    MeshRenderer meshRend;
    private void Awake()
    {
        meshRend = GetComponent<MeshRenderer>();
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            Debug.Log(Time.time);
            StartCoroutine(timeManager.Timer(seconds));

        }
        if (timeManager.hasFinish)
        {
            Debug.Log(Time.time);
            ChangeColor();
            timeManager.hasFinish = false;  
        }

    }

    private void ChangeColor()
    {
        Color color = new Color(Random.Range(0f, 1), Random.Range(0f, 1f), Random.Range(0f, 1f));
        meshRend.material.color = color;
    }
}
