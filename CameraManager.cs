using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class CameraManager : MonoBehaviour
{
    [Header("Camera Positioning")]
    public Vector2 cameraOffset = new Vector2(0f, 0f);
    public float lookAtOffset = 2f;

    [Header("Move Controls")]
    public float inOutSpeed = 10f;
    public float lateralSpeed = 10f;
    public float rotateSpeed = 70f;

    [Header("Move Bounds")]
    public Vector2 minBounds;
    public Vector2 maxBounds;

    [Header("Zoom Controls")]
    public float zoomSpeed = 4f;
    public float nearZoomLimit = 2f;
    public float farZoomLimit = 16f;
    public float startingZoom = 5f;

    [Header("Frog Controls")]
    public GameObject frog;

    IZoomStrategy zoomStrategy;
    Vector3 frameMove;
    float frameRotate;
    float frameZoom;
 
    public Camera cam; // Add "public" right here!


    private void Awake()
    {
        if (cam == null) cam = Camera.main;

        // Pass a fixed starting altitude (e.g., 15f) instead of using the manager's position
        zoomStrategy = new PrespectiveZoomStrategy(cam, cameraOffset, 15f);
    }

    private void OnEnable()
    {
        KeyBoardInputManager.OnMoveInput += UpadateFrameMove;
        KeyBoardInputManager.OnRotateInput += UpadateFrameRotate;
        KeyBoardInputManager.OnZoomInput += UpadateFrameZoom;
        MouseInputManager.OnMoveInput += UpadateFrameMove;
        MouseInputManager.OnRotateInput += UpadateFrameRotate;
        MouseInputManager.OnZoomInput += UpadateFrameZoom;
    }

    private void OnDisable()
    {
        KeyBoardInputManager.OnMoveInput -= UpadateFrameMove;
        KeyBoardInputManager.OnRotateInput -= UpadateFrameRotate;
        KeyBoardInputManager.OnZoomInput -= UpadateFrameZoom;
        MouseInputManager.OnMoveInput -= UpadateFrameMove;
        MouseInputManager.OnRotateInput -= UpadateFrameRotate;
        MouseInputManager.OnZoomInput -= UpadateFrameZoom;
    }
    
    private void UpadateFrameMove(Vector3 moveVector)
    {
         frameMove += moveVector;
    }
    private void UpadateFrameRotate(float rotateAmount)
    {
        frameRotate += rotateAmount;
    }
    private void UpadateFrameZoom(float zoomAmount)
    {
        frameZoom += zoomAmount;
    }

    //private void LateUpdate()
    //{
    //     if (frameMove != Vector3.zero)
    //     {
    //         Vector3 speedModFrameMove = new Vector3(frameMove.x * lateralSpeed, frameMove.y, frameMove.z * inOutSpeed);
    //         transform.position += transform.TransformDirection(speedModFrameMove) * Time.deltaTime;
    //         LockPositionInBounds();
    //         frameMove = Vector3.zero;
    //     }
    //    else if (frameRotate != 0f)
    //    {
    //        frog.transform.Rotate(Vector3.forward* frameRotate * Time.deltaTime * rotateSpeed);
    //        frameRotate = 0f;
    //    }
    //    else if (frameZoom < 0f)
    //    {
    //        zoomStrategy.ZoomIn(cam, Time.deltaTime * Mathf.Abs(frameZoom) * zoomSpeed, nearZoomLimit);
    //        frameZoom = 0f;
    //    }
    //    else if (frameZoom > 0f)
    //    {
    //        zoomStrategy.ZoomOut(cam, Time.deltaTime * frameZoom * zoomSpeed, farZoomLimit);
    //        frameZoom = 0f;
    //    }

    //}
    private void LateUpdate()
    {
        // COMMENT OUT THIS ENTIRE "frameMove" BLOCK BELOW:
        /*
        if (frameMove != Vector3.zero)
        {
            Vector3 speedModFrameMove = new Vector3(frameMove.x * lateralSpeed, frameMove.y, frameMove.z * inOutSpeed);
            transform.position += transform.TransformDirection(speedModFrameMove) * Time.deltaTime;
            LockPositionInBounds();
            frameMove = Vector3.zero;
        }
        */

        if (frameRotate != 0f)
        {
            // This controls your frog's rotation buttons! Keep this active!
            frog.transform.Rotate(Vector3.forward * frameRotate * Time.deltaTime * rotateSpeed);
            frameRotate = 0f;
        }

        // COMMENT OUT THESE ZOOM STRATEGY CALLS SO THEY DON'T TELEPORT THE CAMERA:
        /*
        else if (frameZoom < 0f)
        {
            zoomStrategy.ZoomIn(cam, Time.deltaTime * Mathf.Abs(frameZoom) * zoomSpeed, nearZoomLimit);
            frameZoom = 0f;
        }
        else if (frameZoom > 0f)
        {
            zoomStrategy.ZoomOut(cam, Time.deltaTime * frameZoom * zoomSpeed, farZoomLimit);
            frameZoom = 0f;
        }
        */
    }

    private void LockPositionInBounds()
    {
        transform.position = new Vector3(
                                            Mathf.Clamp(transform.position.x, minBounds.x, maxBounds.x),
                                            transform.position.y,
                                            Mathf.Clamp(transform.position.z, minBounds.y, maxBounds.y)
                                            );

    }
    public void SetCameraPosition(Vector3 offset, float setStartZoom)
    {
        Debug.Log(setStartZoom);
        zoomStrategy.set(cam, offset, setStartZoom);
        Debug.Log(setStartZoom);
    }

}
