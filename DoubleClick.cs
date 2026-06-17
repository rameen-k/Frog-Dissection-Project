using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoubleClick : MonoBehaviour
{
    private float FirstClickTime, TimeBetweenclicks;
    private bool AllowCoroutine;
    private int ClickCounter;
    // Start is called before the first frame update
    void Start()
    {
        FirstClickTime = 0f;
        TimeBetweenclicks = 0.2f;
        ClickCounter = 0;
        AllowCoroutine = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonUp(0))
            ClickCounter += 1;

        if(ClickCounter ==1 && AllowCoroutine)
        {
            FirstClickTime = Time.time;
            StartCoroutine(DoubleClickDetection());
        }
    }

    private IEnumerator DoubleClickDetection()
    {
        AllowCoroutine = false;
        while(Time.time <FirstClickTime+TimeBetweenclicks)
        {
            if(ClickCounter ==2)
            {
                Debug.Log("Double CLick");
                break;
            }
            yield return new WaitForEndOfFrame();
        }
        ClickCounter = 0;
        FirstClickTime = 0f;
        AllowCoroutine = true;
    }
}
