using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class DragHandeler : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public static GameObject ObjectToBeDrag;
    Vector3 StartPosition;
    Transform StartParent;


    #region IBeginDragHandeler implementation
    public void OnBeginDrag(PointerEventData eventData)
    {
        ObjectToBeDrag = gameObject;
        StartPosition = transform.position;
        StartParent = transform.parent;
        GetComponent<CanvasGroup>().blocksRaycasts = false;
    }
    #endregion

    #region IDragHandeler implementation
    public void OnDrag(PointerEventData eventData)
    {
        transform.position = Input.mousePosition;
       
    }
    #endregion

    #region IEndDragHandeler implementation
    public void OnEndDrag(PointerEventData eventData)
    {
        ObjectToBeDrag = null;
        GetComponent<CanvasGroup>().blocksRaycasts = true ;
        if (transform.parent != StartParent)
            transform.position = StartPosition;
        else
              transform.position = StartPosition;

    }
    #endregion

}

