using UnityEngine;

public class MouseInputManager : InputManager
{
    Vector2Int screen;
    float mousePositionOnRotationStart;

    //Events
    public static event MoveInputHandler OnMoveInput;
    public static event RotateInputHandeler OnRotateInput;
    public static event ZoomInputHandeler OnZoomInput;

    public static bool start = true;

    bool isFirstMove = true;
    bool IsMouseButtonDown = false;
    Vector3 mp ;
    Vector3 mpp;

    private void Awake()
    {
        screen = new Vector2Int(Screen.width, Screen.height);
    }

    private void Update()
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
        if (Input.GetMouseButtonDown(0))
        {
            IsMouseButtonDown = true;
        }

        if (IsMouseButtonDown)
        {
            if (isFirstMove)
            {
                mpp = Camera.main.ScreenToViewportPoint(Input.mousePosition);
                isFirstMove = false;
                return;
            }

            mp = Camera.main.ScreenToViewportPoint(Input.mousePosition);

            if (!isValidMouseMove())
            {
                isFirstMove = true;
                return;
            }

            Vector3 currectPos = Camera.main.ScreenToViewportPoint(mp - mpp);
            mpp = mp;
            if (currectPos.x >= 0)
            {
                OnMoveInput?.Invoke(Vector3.right);
            }
            else if (currectPos.x < 0)
            {
                OnMoveInput?.Invoke(-Vector3.right);
            }

         if (currectPos.y > 0)
            {
                OnMoveInput?.Invoke(Vector3.forward);
            }
            else if (currectPos.y < 0)
            {
                OnMoveInput?.Invoke(-Vector3.forward * 2);
            }
        }

        if (Input.GetMouseButtonUp(0))
        {
            IsMouseButtonDown = false;
        }
    }
    private void DoRotation()
    {
        if (Input.GetMouseButtonDown(1))
        {
            mousePositionOnRotationStart = mp.x;
        }
        else if (Input.GetMouseButton(1))
        {
            if (mp.x < mousePositionOnRotationStart)
            {
                OnRotateInput?.Invoke(-1f);
            }
            else if (mp.x > mousePositionOnRotationStart)
            {
                OnRotateInput?.Invoke(1f);
            }
        }
    }
    private void LetsZoom()
    {
        if (Input.mouseScrollDelta.y > 0)
        {
            OnZoomInput?.Invoke(-3f);
        }
        else if (Input.mouseScrollDelta.y < 0)
        {
            OnZoomInput?.Invoke(3f);
        }
    }

    private bool isValidMouseMove()
    {
        return  (mp.y <= screen.y * 1.05f &&
                            mp.y >= screen.y * -0.05f &&
                            mp.x <= screen.x * 1.05f &&
                            mp.x >= screen.x * -0.05f);
    }
}
