using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class OrganPosition : MonoBehaviour
{
    public Transform CameraPosition;
    private Camera camera;
    private FadeObject FO;
    private OrganClickManager OManager;
    public static bool start = false;


    // Start is called before the first frame update
    void Start()
    {
        //FO = GameObject.FindObjectOfType<FadeObject>();
        OManager = GameObject.FindObjectOfType<OrganClickManager>();
        camera = Camera.main;
    }


    private void OnMouseDown()
    {
        if (start)
        {
            OManager.EnableIsolateHide();
            OManager.SetCurrentOrganInstance(this);
            Sequence seq = DOTween.Sequence();
            seq.Append(camera.transform.DOMove(CameraPosition.position, 1.5f));
            seq.Join(camera.transform.DORotate(CameraPosition.rotation.eulerAngles, 1.5f));
        }
    }


}
