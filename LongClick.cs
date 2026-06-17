using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LongClick : MonoBehaviour
{
    private float StartTime, EndTime;
    // Start is called before the first frame update
    void Start()
    {
        StartTime = EndTime = 0f;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
            StartTime = Time.time;

        if (Input.GetMouseButtonUp(0))
            EndTime = Time.time;

        if(EndTime-StartTime >0.5f)
        {
            Debug.Log("Its a Long Click");
            StartTime = EndTime = 0f;
        }
    }
}
