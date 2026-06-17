using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class OrganClickManager : MonoBehaviour
{
    public static OrganClickManager instance;
    public Material AnatomyMaterial;
    public Material TransparentMaterial;

    private void Awake()
    {
        instance = this;
    }
    private OrganPosition currentOrgan = null;

    [SerializeField]
    [Header("All Organs")]
    private GameObject[] OrgansList;

    [Header("Frog's Systems Buttons")]
    public Button Isolate;
    public Button Hide;
    public Button Unhide;
    public Button Undo;

    public void SetCurrentOrganInstance(OrganPosition organ)
    {
        Debug.Log(organ.name);
        if (organ == null)
            return;
        currentOrgan = organ;
            Isolate.onClick.AddListener(changeMaterial);
            Hide.onClick.AddListener(MakeTransparent);
            Unhide.onClick.AddListener(UnhideCurrentOrgan);
            Debug.Log(currentOrgan.name);
    }
    public void changeMaterial()
    {
        currentOrgan.GetComponent<MeshRenderer>().material = AnatomyMaterial;
        //Undo.gameObject.SetActive(true);
    }
    public void MakeTransparent()
    {
        currentOrgan.GetComponent<MeshRenderer>().material = TransparentMaterial;
        //Undo.gameObject.SetActive(true);
    }
    public void UnhideCurrentOrgan()
    {
        currentOrgan.GetComponent<MeshRenderer>().material = AnatomyMaterial;
    }

    #region Button Enable_And_Disable
    private void DisableButton(Button B)
    {
        B.gameObject.SetActive(false);
    }
    private void EnableButton(Button B)
    {
        B.gameObject.SetActive(true);
    }
    #endregion
    
    #region Enable&&Disable IsolateHideUndo
    public void EnableIsolateHide()
    {
        EnableButton(Isolate);
        EnableButton(Hide);
    }
    public void DisableIsolateHideUndo()
    {
        DisableButton(Isolate);
        DisableButton(Hide);
    }
    #endregion

}
