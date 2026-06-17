using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class ValidDesForLable : MonoBehaviour
{
    Transform Parent;
    public GameObject Sourse;
    public GameObject Destination;
    public GameObject image;

    private void Awake()
    {
        Parent = transform.parent;
    }
    public void Validate()
    {
        if (transform.childCount == 0 || Destination.GetComponentInChildren<Image>() == null)
        {
            float a = (80.0f / 255.0f);
            Destination.GetComponentInChildren<Image>().color = new Color(0f, 0f, 0f, a);
            return;
        }
      
        if (Destination.GetComponentInChildren<Image>().GetComponentInChildren<Text>().text == Destination.GetComponent<DestLableName>().Name)
            Destination.GetComponentInChildren<Image>().color =  new Color(0f, 1f, 0f, 1f);
        else
            Destination.GetComponentInChildren<Image>().color =  new Color(1f, 0.1f, 0.1f, 1f);

    }

}
