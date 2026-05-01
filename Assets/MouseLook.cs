using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class MouseLook : MonoBehaviour
{
    public enum RotationAxes
    {
        MouseXAndY = 0,
        MouseX = 1,
        MouseY = 2
    }

    public RotationAxes axes = RotationAxes.MouseXAndY;

    public float sensivityHor = 1.0f;

    public InputAction lookAction;

    private float verticalRotation = 0.0f;

    void Start()
    {
        lookAction = InputSystem.actions.FindAction("Look");

        Rigidbody body = GetComponent<Rigidbody>();
        if (body != null)
        {
            body.freezeRotation = true;
        }
    }

    void Update()
    {
        var lookValue = lookAction.ReadValue<Vector2>();
        var xValue = lookValue.x;
        var yValue = lookValue.y;

        if (axes == RotationAxes.MouseXAndY)
        {
            verticalRotation -= yValue * sensivityHor;
            verticalRotation = Mathf.Clamp(verticalRotation, -45.0f, 45.0f);

            var horizontalRotation = transform.localEulerAngles.y + xValue * sensivityHor;
            transform.localEulerAngles = new Vector3(verticalRotation, horizontalRotation, 0);
        }
        else if (axes == RotationAxes.MouseX)
        {
            transform.Rotate(0, xValue * sensivityHor, 0);
        }
        else
        {
            verticalRotation -= yValue * sensivityHor;
            verticalRotation = Mathf.Clamp(verticalRotation, -45.0f, 45.0f);

            var horizontalRotation = transform.localEulerAngles.y;
            transform.localEulerAngles = new Vector3(verticalRotation, horizontalRotation, 0);
        }
    }
}
