using UnityEngine;
using Unity.Geospatial.HighPrecision;
using Unity.Mathematics;
using System;

/// <summary>
/// A simple free camera to be added to a Unity game object.
/// 
/// Keys:
///	wasd / arrows	- movement
///	q/e 			- up/down (local space)
///	r/f 			- up/down (world space)
///	pageup/pagedown	- up/down (world space)
///	hold shift		- enable fast movement mode
///	right mouse  	- enable free look
///	mouse			- free look / rotation
///     
/// </summary>
public class FreeCam : MonoBehaviour {
    /// <summary>
    /// Normal speed of camera movement.
    /// </summary>
    public float movementSpeed = 100000f;

    /// <summary>
    /// Speed of camera movement when shift is held down,
    /// </summary>
    public float fastMovementSpeed = 500000f;

    /// <summary>
    /// Sensitivity for free look.
    /// </summary>
    public float freeLookSensitivity = 3f;

    /// <summary>
    /// Amount to zoom the camera when using the mouse wheel.
    /// </summary>
    public float zoomSensitivity = 10f;

    /// <summary>
    /// Amount to zoom the camera when using the mouse wheel (fast mode).
    /// </summary>
    public float fastZoomSensitivity = 50f;

    /// <summary>
    /// Set to true when free looking (on right mouse button).
    /// </summary>
    private bool looking = false;

    HPTransform hpTransform;

    private void Start()
    {
        hpTransform = GetComponent<HPTransform>();
    }
    void Update()
    {
        var fastMode = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
        var speed = fastMode ? fastMovementSpeed : movementSpeed;

        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
            hpTransform.SetLocalPosition(hpTransform.LocalPosition + -hpTransform.Right * speed * Time.deltaTime);

        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
            hpTransform.SetLocalPosition(hpTransform.LocalPosition + hpTransform.Right * speed * Time.deltaTime);

        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
            hpTransform.SetLocalPosition(hpTransform.LocalPosition + hpTransform.Forward * speed * Time.deltaTime);

        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
            hpTransform.SetLocalPosition(hpTransform.LocalPosition + -hpTransform.Forward * speed * Time.deltaTime);

        if (Input.GetKey(KeyCode.Q))
            hpTransform.SetLocalPosition(hpTransform.LocalPosition + hpTransform.Up * speed * Time.deltaTime);

        if (Input.GetKey(KeyCode.E))
            hpTransform.SetLocalPosition(hpTransform.LocalPosition + -hpTransform.Up * speed * Time.deltaTime);

        if (Input.GetKey(KeyCode.R) || Input.GetKey(KeyCode.PageUp))
            hpTransform.SetLocalPosition(hpTransform.LocalPosition + new double3(0, 1, 0) * speed * Time.deltaTime);

        if (Input.GetKey(KeyCode.F) || Input.GetKey(KeyCode.PageDown))
            hpTransform.SetLocalPosition(hpTransform.LocalPosition + -new double3(0, 1, 0) * speed * Time.deltaTime);

        if (looking) {
            var eulerAngles = hpTransform.LocalRotation.GetEulerDegrees();
            float newRotationX = eulerAngles.y + Input.GetAxis("Mouse X") * freeLookSensitivity;
            float newRotationY = eulerAngles.x - Input.GetAxis("Mouse Y") * freeLookSensitivity;
            hpTransform.LocalRotation = Quaternion.Euler(newRotationY, newRotationX, 0f);
        }

        float axis = Input.GetAxis("Mouse ScrollWheel");
        if (axis != 0) {
            var zoomSens = fastMode ? fastZoomSensitivity : zoomSensitivity;
            transform.position = transform.position + transform.forward * axis * zoomSens;
        }

        if (Input.GetKeyDown(KeyCode.Mouse1)) {
            StartLooking();
        } else if (Input.GetKeyUp(KeyCode.Mouse1)) {
            StopLooking();
        }

        hpTransform.SetLocalPosition(new double3(
            Math.Max(-500000, Math.Min(hpTransform.LocalPosition.x, 500000)),
            Math.Max(-500000, Math.Min(hpTransform.LocalPosition.y, 500000)),
            Math.Max(-500000, Math.Min(hpTransform.LocalPosition.z, 500000))
        ));
    }

    void OnDisable()
    {
        StopLooking();
    }

    /// <summary>
    /// Enable free looking.
    /// </summary>
    public void StartLooking()
    {
        looking = true;
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    /// <summary>
    /// Disable free looking.
    /// </summary>
    public void StopLooking()
    {
        looking = false;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }
}
