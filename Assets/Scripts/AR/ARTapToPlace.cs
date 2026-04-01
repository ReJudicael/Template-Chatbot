//-----------------------------------------------------------------------
// <copyright file="ARTapToPlace.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Wed Oct 26 2022</date>
//-----------------------------------------------------------------------


using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class ARTapToPlace : MonoBehaviour
{
    [SerializeField] private GameObject arObject;

    [SerializeField] private ARSession arSession;

    [SerializeField] private ARPlaneManager planeManager;

    [SerializeField] private ARRaycastManager raycastManager;

    [SerializeField] private Camera arCamera;

    [SerializeField] private GameObject previewObjectPlacementGO;

    [SerializeField] private GameObject validateUI;

    [SerializeField] private GameObject instructionsUI;

    private List<ARRaycastHit> allRaycastResult;
    private Vector2 centerScreenPoint;
    private bool isPlaced;

    private void LateUpdate()
    {
        if (planeManager.trackables.count == 0 || isPlaced)
            return;

        if (RaycastOnPlane(centerScreenPoint))
        {
            if (!previewObjectPlacementGO.activeSelf)
            {
                previewObjectPlacementGO.SetActive(true);
                instructionsUI.SetActive(false);
            }

            if (!validateUI.activeSelf)
                validateUI.SetActive(true);

            var pose = allRaycastResult[0].pose;
            previewObjectPlacementGO.transform.position = pose.position;

            var targetPosition = new Vector3(arCamera.transform.position.x,
                previewObjectPlacementGO.transform.position.y,
                arCamera.transform.position.z);

            previewObjectPlacementGO.transform.LookAt(targetPosition);
            previewObjectPlacementGO.transform.forward = -previewObjectPlacementGO.transform.forward;
        }
    }

    public void Setup(GameObject go)
    {
        Init(go);
        enabled = true;
    }

    private void Init(GameObject go)
    {
        centerScreenPoint = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
        arObject = go;

        Reload();
    }

    private bool RaycastOnPlane(Vector2 screenPoint)
    {
        return raycastManager.Raycast(screenPoint, allRaycastResult, TrackableType.PlaneWithinPolygon);
    }

    private void SetActiveARPlaneDetection(bool value)
    {
        foreach (var plane in planeManager.trackables)
            plane.gameObject.SetActive(value);

        planeManager.enabled = value;
    }

    // Reference: Canvas/SafeArea/ARScenePage/ARValidateButton (Button)
    public void ValidateObjectPlacement()
    {
        isPlaced = true;

        arObject.transform.position = previewObjectPlacementGO.transform.position;
        arObject.transform.rotation = previewObjectPlacementGO.transform.rotation;
        arObject.SetActive(true);

        validateUI.SetActive(false);
        previewObjectPlacementGO.SetActive(false);
        SetActiveARPlaneDetection(false);
    }

    // Reference: Canvas/SafeArea/ARScenePage/Header (SetHeader)
    public void Reload()
    {
        isPlaced = false;

        arObject.SetActive(false);
        validateUI.SetActive(false);
        previewObjectPlacementGO.SetActive(false);

        instructionsUI.SetActive(true);
        allRaycastResult = new List<ARRaycastHit>();

        arSession.Reset();
        SetActiveARPlaneDetection(true);
    }
}