using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FadeObject : MonoBehaviour
{
    #region Initialization
    [SerializeField]
    [Header("Digestive System")]
    private GameObject[] DSystem;

    [SerializeField]
    [Header("Respiratory System")]
    private GameObject[] RSystem;

    [SerializeField]
    [Header("Excretory System")]
    private GameObject[] ESystem;

    [SerializeField]
    [Header("Circulatory System")]
    private GameObject[] CSystem;

    [SerializeField]
    [Header("Nervous System")]
    private GameObject[] NSystem;

    [SerializeField]
    [Header("Reproductive_Male System")]
    private GameObject[] R_MSystem;

    [Header("Frog's Systems Buttons")]
    public Button Digestive;
    public Button Respiratory;
    public Button Excretory;
    public Button Circulatory;
    public Button Nervous;
    public Button Reproductive_Male;
    public Button Reset;
    public Button Isolate;
    public Button Hide;
    public Button Unhide;
    public Button Undo;
    public Button View_Systems;
    public Button View_Organs;
    public GameObject FrogSystems_Buttons;

    [Header("Materials Required")]
    public Material Transparent;
    public Material Haslet;

    [Header("Frog Anatomy")]
    public GameObject FrogAnatomy;

    private ButtonHandler B;
    private MeshRenderer[] meshRenderer;
    private MeshRenderer[] fatbodies;

    Camera camera;
    #endregion

    private void Awake()
    {
        camera = Camera.main;
    }
    private void Start()
    {
        B = GameObject.FindObjectOfType<ButtonHandler>();
        B.EnableMoves();
        OnClickButtons();
    }

    public void OnClickButtons()
    {
        Digestive.onClick.AddListener(ShowDigestiveSystem);  
        Respiratory.onClick.AddListener(ShowRespiratorySystem);
        Excretory.onClick.AddListener(ShowExcretorySystem);
        Nervous.onClick.AddListener(ShowNervousSystem);
        Circulatory.onClick.AddListener(ShowCirculatorySystem);
        Reproductive_Male.onClick.AddListener(ShowMaleReproductive);
        Reset.onClick.AddListener(ResetAnatomy);
        View_Systems.onClick.AddListener(ActiveAllSystemsButtons);
        View_Organs.onClick.AddListener(ActiveIsolate_Hide_Unhide);

    }
    public void ActiveAllSystemsButtons()
    {
        FrogSystems_Buttons.gameObject.SetActive(true);
        Isolate.gameObject.SetActive(false);
        Hide.gameObject.SetActive(false);
        Unhide.gameObject.SetActive(false);
        Undo.gameObject.SetActive(false);
    }
    public void ActiveIsolate_Hide_Unhide()
    {
        FrogSystems_Buttons.gameObject.SetActive(true);
        DisableButton(Digestive);
        DisableButton(Respiratory);
        DisableButton(Excretory);
        DisableButton(Circulatory);
        DisableButton(Nervous);
        DisableButton(Reproductive_Male);
    }

    #region Enable_And_Disable_Systems

    private void ShowDigestiveSystem()
    {
        camera.transform.position = new Vector3(0f, 10f,7.6f);
        ApplyTransparentMaterial();
        foreach (GameObject organ in DSystem)
           organ.GetComponent<MeshRenderer>().material = Haslet;
    }
    private void ShowRespiratorySystem()
    {
        camera.transform.position = new Vector3(0f, 9f, 9f);
        ApplyTransparentMaterial();
        foreach (GameObject organ in RSystem)
            organ.GetComponent<MeshRenderer>().material = Haslet;
    }
    private void ShowExcretorySystem()
    {
        camera.transform.position = new Vector3(0f, 5f, 5f);
        ApplyTransparentMaterial();
        foreach (GameObject organ in ESystem)
        {
            if(organ.CompareTag("Fat"))
            {
                fatbodies = organ.GetComponentsInChildren<MeshRenderer>();
                foreach (MeshRenderer g in fatbodies)
                    g.material = Haslet;
            }
            else
                organ.GetComponent<MeshRenderer>().material = Haslet;
        }

    }
    private void ShowCirculatorySystem()
    {
        camera.transform.position = new Vector3(0f, 14.5f, 6f);
        ApplyTransparentMaterial();
        foreach (GameObject organ in CSystem)
            organ.GetComponent<MeshRenderer>().material = Haslet;
    }
    private void ShowNervousSystem()
    {
        camera.transform.position = new Vector3(0f, 9.3f, 10f);
        ApplyTransparentMaterial();
        foreach (GameObject organ in NSystem)
            organ.GetComponent<MeshRenderer>().material = Haslet;
    }
    private void ShowMaleReproductive()
    {
        camera.transform.position = new Vector3(0f, 5f, 6f);
        ApplyTransparentMaterial();
        foreach (GameObject organ in R_MSystem)
            organ.GetComponent<MeshRenderer>().material = Haslet;
    }
    public void ResetAnatomy()
    {
        camera.transform.position = new Vector3(0f, 15.5f, 6.4f);
        B.EnaableAllAnatomy();
        ApplyOriginalMaterial();
    }
    public void ApplyTransparentMaterial()
    {
        meshRenderer = FrogAnatomy.GetComponentsInChildren<MeshRenderer>();
        foreach (MeshRenderer organ in meshRenderer)
            organ.material = Transparent;
    }
    public void ApplyOriginalMaterial()
    {
        meshRenderer = FrogAnatomy.GetComponentsInChildren<MeshRenderer>();
        foreach (MeshRenderer organ in meshRenderer)
            organ.material = Haslet;
    }
    private void SetCameraPosition(Vector3 Cam_position)
    {
        camera.transform.position = Cam_position
;
    }
    #endregion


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


}
