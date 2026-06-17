using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DrawLine : MonoBehaviour
{
    private LineRenderer Line;
    private float counter;
    private float dist;

    public Transform origin, destination;
    public float LineDrawSpeed = 6f;

   // public GameObject previous;
    public bool done;

    // Start is called before the first frame update
    void Start()
    {
        Line = GetComponent<LineRenderer>();
        Line.SetPosition(0, origin.position);
        Line.startWidth = 0.2f;
        Line.endWidth = 0.2f;

        dist = Vector3.Distance(origin.position, destination.position);
        done = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (counter < dist)
        {
            counter += 0.1f / LineDrawSpeed;
            float x = Mathf.Lerp(0, dist, counter); // gives the interpolated float result between the two float values.
            Vector3 pointA = origin.position;
            Vector3 pointB = destination.position;

            Vector3 pointALongLine = x * Vector3.Normalize(pointB - pointA) + pointA;
            Line.SetPosition(1, pointALongLine);
        }
        else
        {
            done = true;
        }

    }
}
