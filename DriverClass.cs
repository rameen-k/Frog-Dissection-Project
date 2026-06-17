using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class DriverClass : MonoBehaviour
{
    public GameObject Anatomy;
    public GameObject inputManager;
    public GameObject labelManger;
    public GameObject buttonManger;
    public GameObject anatomyManger;
    public GameObject Scene1;
    public Button StartButton;
    public Button StartFrogDissection;
    public Button StartExploration;
    public Canvas StartScreen;
    public Canvas MainCanvas;
    private OrganPosition[] OPs;

    private void Start()
    {
        inputManager.gameObject.SetActive(false);
        labelManger.gameObject.SetActive(false);
        buttonManger.gameObject.SetActive(false);
        anatomyManger.gameObject.SetActive(false);
        MainCanvas.gameObject.SetActive(false);
        StartFrogDissection.gameObject.SetActive(false);
        StartButton.onClick.AddListener(ShowScreen2);
        StartExploration.onClick.AddListener(ExploringBegin);

    }

    public void ShowScreen2()
    {
        Scene1.gameObject.SetActive(false);
        StartFrogDissection.gameObject.SetActive(true);
    }
    public void StartDissection()
    {
        StartScreen.gameObject.SetActive(false);
        MainCanvas.gameObject.SetActive(true);
        labelManger.gameObject.SetActive(true);
        buttonManger.gameObject.SetActive(true);
        inputManager.gameObject.SetActive(true);
        anatomyManger.gameObject.SetActive(true);
        OrganPosition.start = true;
    }

    public void ExploringBegin()
    {
        //anatomyManger.gameObject.SetActive(true);
    }

}
