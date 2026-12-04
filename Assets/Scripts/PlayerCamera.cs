using Unity.Cinemachine;
using UnityEngine;

public class PlayerCamera : MonoBehaviour
{


    //REDUNDANT, NOT USED ANYWHERE


    Vector2 _mouseAbsolute;
    Vector2 _smoothMouse;

    public Vector2 clampInDegrees = new Vector2(360, 180);
    public bool lockCursor;
    public Vector2 sensitivity = new Vector2(2, 2);
    public Vector2 smoothing = new Vector2(3, 3);
    public Vector2 targetDirection;
    public Vector2 targetCharacterDirection;

    public GameObject characterBody;

    private void Start()
    {
        targetDirection = transform.localRotation.eulerAngles;
        
        targetCharacterDirection = characterBody.transform.localRotation.eulerAngles;
        
    }

    public void ProcessLook(Vector2 input)
    {
        float mousex = input.x;
        float mousey = input.y;

        if (lockCursor)
        {
            Cursor.lockState = CursorLockMode.Locked;
        }


        var targetOrientation = Quaternion.Euler(targetDirection);
        var targetCharacterOrientation = Quaternion.Euler(targetCharacterDirection);


        var mouseDelta = new Vector2(mousex, mousey);

        // Scale input against the sensitivity setting and multiply that against the smoothing value.
        mouseDelta = Vector2.Scale(mouseDelta, new Vector2(sensitivity.x * smoothing.x, sensitivity.y * smoothing.y));

        
        _smoothMouse.x = Mathf.Lerp(_smoothMouse.x, mouseDelta.x, 1f / smoothing.x);
        _smoothMouse.y = Mathf.Lerp(_smoothMouse.y, mouseDelta.y, 1f / smoothing.y);

        
        _mouseAbsolute += _smoothMouse;

        // Clamp and apply the local x value first, so as not to be affected by world transforms. 
        if (clampInDegrees.x < 360)
            _mouseAbsolute.x = Mathf.Clamp(_mouseAbsolute.x, -clampInDegrees.x * 0.5f, clampInDegrees.x * 0.5f);

        // Then clamp and apply the global y value.
        if (clampInDegrees.y < 360)
            _mouseAbsolute.y = Mathf.Clamp(_mouseAbsolute.y, -clampInDegrees.y * 0.5f, clampInDegrees.y * 0.5f);

        transform.localRotation = Quaternion.AngleAxis(-_mouseAbsolute.y, targetOrientation * Vector3.right) * targetOrientation;
        
        
        var yRotation = Quaternion.AngleAxis(_mouseAbsolute.x, Vector3.up);
        characterBody.transform.localRotation = yRotation * targetCharacterOrientation;
        
        

    }
}
