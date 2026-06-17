using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeyBoardInputManager : InputManager
{
    //Events
    public static event MoveInputHandler OnMoveInput;
    public static event RotateInputHandeler OnRotateInput;
    public static event ZoomInputHandeler OnZoomInput;
    public static bool start = true;

    // Update is called once per frame
    void Update()
    {
        if (start)
        {
            //Movement
            LetsMove();

            //rotation
            DoRotation();

            //zoom
            LetsZoom();
        }
   
    }

    private void LetsMove()
    {
        if (Input.GetKey(KeyCode.UpArrow))
        {
            OnMoveInput?.Invoke(10 * Vector3.up);
        }
        if (Input.GetKey(KeyCode.DownArrow))
        {
            OnMoveInput?.Invoke(10 * Vector3.down);
        }
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            OnMoveInput?.Invoke(Vector3.left);
        }
        if (Input.GetKey(KeyCode.RightArrow))
        {
            OnMoveInput?.Invoke(Vector3.right);
        }
    }
    private void DoRotation()
    {
        if (Input.GetKey(KeyCode.A))
        {
            OnRotateInput?.Invoke(-1f);
        }
        if (Input.GetKey(KeyCode.S))
        {
            OnRotateInput?.Invoke(1f);
        }
    }
    private void LetsZoom()
    {
        if (Input.GetKey(KeyCode.Q))
        {
            OnZoomInput?.Invoke(-1f);
        }
        if (Input.GetKey(KeyCode.W))
        {
            OnZoomInput?.Invoke(1f);
        }
    }
}

