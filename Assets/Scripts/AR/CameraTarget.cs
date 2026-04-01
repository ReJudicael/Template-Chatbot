//-----------------------------------------------------------------------
// <copyright file="CameraTarget.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Thu Oct 27 2022</date>
//-----------------------------------------------------------------------


// https://forum.unity.com/threads/mobile-touch-to-orbit-pan-and-zoom-camera-without-fix-target-in-one-script.522607/#post-3531342

using UnityEngine;

public class CameraTarget : MonoBehaviour
{
    [SerializeField] private Transform target;

    [SerializeField] private Vector3 initTargetOffset;

    [SerializeField] private float maxDistance = 10f;

    [SerializeField] private float minDistance = 0.6f;

    [SerializeField] private float xSpeed = 5.0f;

    [SerializeField] private float ySpeed = 5.0f;

    [SerializeField] private int yMinLimit = -80;

    [SerializeField] private int yMaxLimit = 80;

    [SerializeField] private float zoomRate = 0.0004f;

    [SerializeField] private float zoomDampening = 0.1f;

    [SerializeField] private float moveRate = 0.001f;

    [SerializeField] private float panSpeed = 0.02f;

    [SerializeField] private float scrollSpeed = 0.5f;
    
    [SerializeField] private float speedMultiplierForNotMobileDevice = 10f;
    
    private float currentDistance;

    private Quaternion currentRotation;
    private Vector3 delta;
    private float desiredDistance;
    private Quaternion desiredRotation;

    private float distance;

    private Vector3 firstPosition;

    private Vector3 initPosition;
    private Quaternion initRotation;
    private Vector3 lastOffset;
    private Vector3 position;
    private Quaternion rotation;
    private Vector3 secondPosition;

    private Vector3 targetOffset;
    private float xDeg;
    private float yDeg;

    private float DeltaTime => Time.deltaTime * 60f;

    private void Awake()
    {
        enabled = false;
    }

    private void LateUpdate()
    {
#if !UNITY_EDITOR && (UNITY_IOS || UNITY_ANDROID)
        switch (Input.touchCount)
        {
            case 2:
                desiredDistance += CalculateZoomDelta() * zoomRate * Mathf.Abs(desiredDistance) * DeltaTime;
                break;
            case 1 when Input.GetTouch(0).phase == TouchPhase.Moved:
            {
                var deltaPosition = Input.GetTouch(0).deltaPosition;
                xDeg += deltaPosition.x * xSpeed * panSpeed;
                yDeg -= deltaPosition.y * ySpeed * panSpeed;
                yDeg = ClampAngle(yDeg, yMinLimit, yMaxLimit);
                break;
            }
        }

#else // !UNITY_EDITOR && (UNITY_IOS || UNITY_ANDROID)
        
        if (Input.mouseScrollDelta.y != 0)
            desiredDistance -= Input.mouseScrollDelta.y * scrollSpeed * Mathf.Abs(desiredDistance);

        if (Input.GetMouseButton(0))
        {
            xDeg += Input.GetAxis("Mouse X") * xSpeed * panSpeed * speedMultiplierForNotMobileDevice;
            yDeg -= Input.GetAxis("Mouse Y") * ySpeed * panSpeed * speedMultiplierForNotMobileDevice;
            yDeg = ClampAngle(yDeg, yMinLimit, yMaxLimit);
        }
        
#endif // !UNITY_EDITOR && (UNITY_IOS || UNITY_ANDROID)


        desiredRotation = Quaternion.Euler(yDeg, xDeg, 0);
        transform.rotation = Quaternion.Lerp(transform.rotation, desiredRotation, DeltaTime * zoomDampening);

        if (Input.GetMouseButtonDown(1))
        {
            firstPosition = Input.mousePosition;
            lastOffset = targetOffset;
        }

        if (Input.GetMouseButton(1))
        {
            delta = (Input.mousePosition - firstPosition) * moveRate;
            targetOffset = lastOffset + transform.right * delta.x + transform.up * delta.y;
        }

        desiredDistance = Mathf.Clamp(desiredDistance, minDistance, maxDistance);
        currentDistance = Mathf.Lerp(currentDistance, desiredDistance, DeltaTime * zoomDampening);
        transform.position = target.position - transform.forward * currentDistance - targetOffset;
    }

    public void Setup(Transform t)
    {
        Init(t);
        enabled = true;
    }

    private void Init(Transform t)
    {
        target = t;

        distance = Vector3.Distance(transform.position, target.position);
        currentDistance = desiredDistance = distance;

        position = initPosition = transform.position;
        rotation = initRotation = transform.rotation;
        currentRotation = desiredRotation = initRotation;

        xDeg = Vector3.Angle(Vector3.right, transform.right);
        yDeg = Vector3.Angle(Vector3.up, transform.up);

        targetOffset = initTargetOffset;
    }

    private static float ClampAngle(float angle, float min, float max)
    {
        if (angle < -360)
            angle += 360;
        if (angle > 360)
            angle -= 360;

        return Mathf.Clamp(angle, min, max);
    }

    private float CalculateZoomDelta()
    {
        var touchZero = Input.GetTouch(0);
        var touchOne = Input.GetTouch(1);

        var prevTouchDeltaMag = (touchZero.position - touchZero.deltaPosition - touchOne.position + touchOne.deltaPosition).magnitude;
        var touchDeltaMag = (touchZero.position - touchOne.position).magnitude;

        return prevTouchDeltaMag - touchDeltaMag;
    }

    // Reference: Canvas/SafeArea/3DScenePage/Header (SetHeader)
    public void Reload()
    {
        transform.position = position = initPosition;
        transform.rotation = rotation = initRotation;
        currentRotation = desiredRotation = initRotation;

        distance = Vector3.Distance(transform.position, target.position);
        currentDistance = desiredDistance = distance;

        xDeg = Vector3.Angle(Vector3.right, transform.right);
        yDeg = Vector3.Angle(Vector3.up, transform.up);

        targetOffset = initTargetOffset;
    }
}