using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class ButtonHandler : MonoBehaviour
{
    #region Initialization
    [Header("Objects to Be Deal")]
    public GameObject Muscles;
    public GameObject Bones;
    public GameObject Organs;
    public GameObject LableLines;
    public GameObject Frog;

    [Header("Available Buttons")]
    //First_Scene Buttons
    public Button Muscle_Button;
    public Button Bone_Button;
    public Button Organ_Button;
    public Button Lable_Button;
    
    //Labeling scene buttons
    public Button Submit_Button;
    public Button Back_Button;
    public Button Reset_Button;
    public Button Explore_Button;

    //Options Window's Buttons
    public Button View_Systems;
    public Button View_Anatomy;

    //ExploreSystems Buttons
    public Button Reset;
    public Button Isolate;
    public Button Hide;
    public Button Unhide;
    public Button Undo;

    public GameObject ViewSystemsAndOrgans;
    public GameObject FrogSystems_Buttons;

    [Header("Canvas Setting")]
    public Canvas canvas;
    public GameObject LablePanel;

    [Header("Materials")]
    public Material OrganMaterial;

    private FadeObject FO;
    private MeshRenderer[] meshRenderer;
    private OrganPosition[] AllAnatomy;
    private LabelHandler l1;
    CameraManager CM;
    Camera camera;
    #endregion

    private void Awake()
    {
        camera = Camera.main;
    }
    private void Start()
    {
        l1 = GameObject.FindObjectOfType<LabelHandler>();
        CM = GameObject.FindObjectOfType<CameraManager>();
        l1.GetScripts();
        LableLines.SetActive(false);
        DisableButton(Submit_Button);
        DisableButton(Back_Button);
        DisableButton(Reset_Button);
        DisableObject(ViewSystemsAndOrgans);
        DisableObject(LablePanel);
        DisableObject(FrogSystems_Buttons);
        ShowAndHideObject();
    }
    
    public void ShowAndHideObject()
    {
        Muscle_Button.onClick.AddListener(MuscleButtonHandler);
        Bone_Button.onClick.AddListener(BoneButtonHandler);
        Organ_Button.onClick.AddListener(OrganButtonHandler);
        Lable_Button.onClick.AddListener(InstantiateLablingSetup);
        Submit_Button.onClick.AddListener(IsCorrectLables);
    }

    // Initialize Labeling Setup 
    private void InstantiateLablingSetup()
    {
        OrganButtonHandler();
        EnableButton(Submit_Button);
        EnableButton(Back_Button);
        EnableButton(Reset_Button);
        LableLines.SetActive(true);
        DisableButton(Muscle_Button);
        DisableButton(Bone_Button);
        DisableButton(Organ_Button);
        DisableButton(Lable_Button);
        DisableButton(Explore_Button);
        EnableObject(LablePanel);
        l1.StartLabeling();
    }

    // ███████████████████████████████████████████████████████████████████████████████████████████████████████
    // ████ Muscle, Skeleton, and Anatomy Button Functionlalities------ ██████████████████████████████████████
    // ███████████████████████████████████████████████████████████████████████████████████████████████████████
    public void MuscleButtonHandler()
    {
        MuscleButtonFunctionality();
    }
    private void MuscleButtonFunctionality()
    {
        GetAllObjectstofTypeMeshRenderer(ref meshRenderer, Muscles);
        EnableScript(meshRenderer);

        GetAllObjectstofTypeMeshRenderer(ref meshRenderer, Bones);
        EnableScript(meshRenderer);

        GetAllObjectstofTypeMeshRenderer(ref meshRenderer, Organs);
        EnableScript(meshRenderer);

    }

    public void BoneButtonHandler()
    {
        BoneButtonFunctionality();
    }
    private void BoneButtonFunctionality()
    {
        GetAllObjectstofTypeMeshRenderer(ref meshRenderer, Muscles);
        DisableScript(meshRenderer);

        GetAllObjectstofTypeMeshRenderer(ref meshRenderer, Bones);
        EnableScript(meshRenderer);

        GetAllObjectstofTypeMeshRenderer(ref meshRenderer, Organs);
        EnableScript(meshRenderer);
    }

    public void OrganButtonHandler()
    {
        OrganButtonFunctionality();
    }
    private void OrganButtonFunctionality()
    {
        GetAllObjectstofTypeMeshRenderer(ref meshRenderer, Muscles);
        DisableScript(meshRenderer);

        GetAllObjectstofTypeMeshRenderer(ref meshRenderer, Bones);
        DisableScript(meshRenderer);

        GetAllObjectstofTypeMeshRenderer(ref meshRenderer, Organs);
        EnableScript(meshRenderer);

    }


    //------ Disable and enable Scripts ------
    private void EnableScript(MeshRenderer[] meshRenderer)
    { 
        foreach (MeshRenderer script in meshRenderer)
            script.enabled = true;
    }
    private void DisableScript(MeshRenderer[] meshRenderer)
    {
        foreach (MeshRenderer script in meshRenderer)
            script.enabled = false;
    }


    //------ Disable and enable Buttons ------
    private void DisableButton(Button B)
    {
        B.gameObject.SetActive(false);
    }
    private void EnableButton(Button B)
    {
        B.gameObject.SetActive(true);
    }


    //------ Disable and enable GameObject ------
    private void DisableObject(GameObject g)
    {
        g.gameObject.SetActive(false);
    }
    private void EnableObject(GameObject g)
    {
        g.gameObject.SetActive(true);
    }

    
    //------ Back to main Screen ------
    public void BackToMainScene()
    {
        OrganPosition.start = false;
        EnableMoves();
        ResetCamera();
        LableLines.SetActive(false);
        DisableButton(Submit_Button);
        DisableButton(Back_Button);
        DisableButton(Reset_Button);
        DisableObject(LablePanel);
        DisableObject(FrogSystems_Buttons);

        EnableButton(Muscle_Button);
        EnableButton(Bone_Button);
        EnableButton(Organ_Button);
        EnableButton(Lable_Button);
        EnableButton(Explore_Button);
        MuscleButtonHandler();
        ApplyOriginalMaterial();
        camera.transform.position = new Vector3(0f, 36f, 0f);
        camera.transform.rotation = Quaternion.Euler(90, 0, 0);
        Frog.gameObject.transform.rotation = Quaternion.identity;
    }
    private void ResetCamera()
    { 
        camera.transform.position = new Vector3(0f, 36f, 0f);
    }
    public void EnableMoves()
    {
        //Enable Keyboard Movement
        KeyBoardInputManager.start = true;

        //Enable Mouse Movement
        //MouseInputManager.start = true;
    }
    public void DisableMoves()
    {
        //Enable Keyboard Movement
        KeyBoardInputManager.start = false;

        //Enable Mouse Movement
        MouseInputManager.start = false;
    }

    //------ Get SCripts ------
    private void GetAllObjectstofTypeMeshRenderer(ref MeshRenderer[] meshRenderer, GameObject gameObject)
    {
        meshRenderer = gameObject.GetComponentsInChildren<MeshRenderer>();
    }


    //------ Checking Label ------
    private void IsCorrectLables()
    {
        l1.onSubmit();
    }
    public void ResetLables()
    {
        LablePanel = l1.ResetLables();
    }


    //------ ExploringAnatomy ------
    public void ViewAnatomy_Or_System()
    {
        EnableObject(ViewSystemsAndOrgans);
        View_Systems.onClick.AddListener(StartExploringSystem);
        View_Anatomy.onClick.AddListener(StartExploringOrganbyOrgan);
    }
    public void StartExploringSystem()
    {
        camera.transform.position = new Vector3(0f, 15.5f, 6.4f);
        CM.SetCameraPosition(camera.transform.position, 15.5f);
        FO = GameObject.FindObjectOfType<FadeObject>();
        DisableObject(ViewSystemsAndOrgans);
        OrganButtonHandler();
        EnableButton(Back_Button);
        EnableButton(View_Systems);
        DisableButton(Reset_Button);
        DisableButton(Muscle_Button);
        DisableButton(Bone_Button);
        DisableButton(Organ_Button);
        DisableButton(Lable_Button);
        DisableButton(Explore_Button);
        l1.SetCameraAndFrogPositions();
        l1.StopMovement();
    }
    public void StartExploringOrganbyOrgan()
    {
        camera.transform.position = new Vector3(0f, 15.5f, 6.4f);
        DisableObject(ViewSystemsAndOrgans);
        OrganButtonHandler();
        EnableButton(Back_Button);
        DisableButton(Reset_Button);
        DisableButton(Muscle_Button);
        DisableButton(Bone_Button);
        DisableButton(Organ_Button);
        DisableButton(Lable_Button);
        DisableButton(Explore_Button);
        l1.SetCameraAndFrogPositions();
        l1.StopMovement();
        OrganPosition.start = true;
    }
    public void DisableAllAnatomy()
    {
        GetAllObjectstofTypeMeshRenderer(ref meshRenderer, Organs); ;
        DisableScript(meshRenderer);
    }
    public void EnaableAllAnatomy()
    {
        GetAllObjectstofTypeMeshRenderer(ref meshRenderer, Organs); ;
        EnableScript(meshRenderer);
    }

    public void ApplyOriginalMaterial()
    {
        GetAllObjectstofTypeMeshRenderer(ref meshRenderer, Organs);
        foreach (MeshRenderer organ in meshRenderer)
            organ.material = OrganMaterial;
    }

}
