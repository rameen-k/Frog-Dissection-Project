using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LabelHandler : MonoBehaviour
{
    public GameObject DestinationPanel;
    public GameObject LablePanel;
    public GameObject OriginalLabelPanel;
    public Canvas canvas;
    public GameObject LablesLines;
    public GameObject Frog;

    private GameObject NewInstanceOfLablePanel;
    private RectTransform LablePos;

    private Transform[] PipesTransformsArray;
    private Transform[] DestPlaceHolderTransforms;

    public Button Submit;
    private ValidDesForLable [] Scripts;
    private ValidDesForLable ChangelableBackGround;
    Camera camera;

    private void Start()
    {
        camera = Camera.main;
        ChangelableBackGround = GameObject.FindObjectOfType<ValidDesForLable>();
        GetTransformsOfObjects(ref PipesTransformsArray, ref LablesLines);
        GetTransformsOfObjects(ref DestPlaceHolderTransforms, ref DestinationPanel);
    }

    private void Update()
    {
        AlignPlaceHolderswithLines();
    }
    public void StartLabeling()
    {
        SetCameraAndFrogPositions();
        StopMovement();
        AlignPlaceHolderswithLines();
    }

    public void SetCameraAndFrogPositions()
    {
        Frog.transform.rotation = Quaternion.identity;
        camera.transform.position = new Vector3(0f, 15.5f, 6.5f);
 
    }

    public void StopMovement()
    {
        //Stop KeyBorad Movement
        //KeyBoardInputManager.start = false;

        //Stop mouse movement
        MouseInputManager.start = false;
    }
  
    public void onSubmit()
    {
        ValidateEachLable(ref Scripts);
    }
    
    private void ValidateEachLable(ref ValidDesForLable[] Scripts)
    {
        if (Scripts == null)
            return;
        
        foreach (ValidDesForLable s in Scripts)
            s.Validate();
    }

    private void GetAllObjectstofTypeValidDesForLable(ref ValidDesForLable[] Scripts, ref GameObject DestinationPanel)
    {
        Scripts = DestinationPanel.GetComponentsInChildren<ValidDesForLable>();
    }
    public void GetScripts()
    {
        GetAllObjectstofTypeValidDesForLable(ref Scripts, ref DestinationPanel);
    }

    public GameObject ResetLables()
    {
        LablePos = LablePanel.gameObject.GetComponent<RectTransform>();
        DeleteGameObject(LablePanel);
        NewInstanceOfLablePanel = Instantiate(OriginalLabelPanel, LablePos.position, LablePos.rotation, canvas.transform);
        LablePanel = NewInstanceOfLablePanel;
        DestinationPanel = GetDestinationPanel();
        GetTransformsOfObjects(ref DestPlaceHolderTransforms, ref DestinationPanel);
        GetScripts();
        AlignPlaceHolderswithLines();
        return LablePanel;
    }
    private void DeleteGameObject(GameObject gameObject)
    {
        Destroy(gameObject);
    }

    private void GetTransformsOfObjects(ref Transform[] transform, ref GameObject gameObject)
    {
        transform = new Transform[gameObject.transform.childCount];

        for (int i=0; i < gameObject.transform.childCount; i++)
            transform[i] = gameObject.transform.GetChild(i);
    }
    public void AlignPlaceHolderswithLines()
    {
        for (var i = 0; i < LablesLines.transform.childCount; i++) 
        {
            var pos = Camera.main.WorldToScreenPoint(PipesTransformsArray[i].transform.position);
            DestPlaceHolderTransforms[i].transform.position = pos;
        }
    }

    private GameObject Get_Nth_ChildofParent(ref GameObject Parent, int n)
   {
        if(Parent != null)
            if(Parent.transform.GetChild(n).gameObject)
                return Parent.transform.GetChild(n).gameObject;
        return null;
   }
    public GameObject GetDestinationPanel()
    {
        return Get_Nth_ChildofParent(ref NewInstanceOfLablePanel, 1);
    }
}
