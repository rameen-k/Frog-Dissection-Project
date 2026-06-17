using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class InputManager : MonoBehaviour
{
    public delegate void MoveInputHandler(Vector3 moveVector);          //Making function pointer....
    public delegate void RotateInputHandeler(float rotateAmount);
    public delegate void ZoomInputHandeler(float zoomAmount);
}
