//-----------------------------------------------------------------------
// <copyright file="UpdateUserLocation.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Tue Oct 25 2022</date>
//-----------------------------------------------------------------------


using System.Collections;
using TAVU;
using UnityEngine;
using UnityEngine.Android;
using UnityEngine.Events;

public class UpdateUserLocation : MonoBehaviour
{
    [SerializeField] private float desiredAccuracyInMeters = 500f;

    [SerializeField] private float updateDistanceInMeters = 500f;

    [SerializeField] private float updateLocationDelayInSeconds = 30f;

    public UnityEvent<Location> OnLocationUpdate;
    private bool allowStartLocationCoroutine;

    private bool allowUpdateLocationCoroutine;

    private Coroutine startLocationCoroutine;
    private Coroutine updateLocationCoroutine;

    private void Awake()
    {
        Initialize();
    }

    private void OnEnable()
    {
        StartLocation();
    }

    private void OnDisable()
    {
        StopLocation();
    }

    private void Initialize()
    {
        enabled = Input.location.isEnabledByUser;
        if (enabled)
        {
            allowStartLocationCoroutine = true;
            return;
        }

#if UNITY_ANDROID
        if (!Permission.HasUserAuthorizedPermission(Permission.FineLocation))
        {
            var callbacks = new PermissionCallbacks();
            callbacks.PermissionGranted += _ =>
            {
                enabled = true;
                allowStartLocationCoroutine = true;
            };
            Permission.RequestUserPermission(Permission.FineLocation, callbacks);
        }
#endif // UNITY_ANDROID
    }

    private void StartLocation()
    {
        if (allowStartLocationCoroutine)
        {
            allowStartLocationCoroutine = false;
            startLocationCoroutine = StartCoroutine(StartLocation(desiredAccuracyInMeters, updateDistanceInMeters));
        }
    }

    private void StopLocation()
    {
        if (!allowStartLocationCoroutine)
        {
            allowStartLocationCoroutine = true;
            if (startLocationCoroutine != null)
                StopCoroutine(startLocationCoroutine);
        }

        if (allowUpdateLocationCoroutine)
        {
            allowUpdateLocationCoroutine = false;
            StopCoroutine(updateLocationCoroutine);
            Input.location.Stop();
        }
    }

    private IEnumerator StartLocation(float accuracyInMeters, float distanceInMeters)
    {
        Input.location.Start(accuracyInMeters, distanceInMeters);

        var maxWait = 15;
        while (Input.location.status == LocationServiceStatus.Initializing && maxWait > 0)
        {
            yield return new WaitForSecondsRealtime(1);
            --maxWait;
        }

        if (maxWait < 1)
        {
            Debug.Log("Timed out");
            yield break;
        }

        if (Input.location.status != LocationServiceStatus.Running)
        {
            Debug.LogFormat("Unable to determine device location. Failed with status {0}", Input.location.status);
            yield break;
        }

        if (!allowUpdateLocationCoroutine)
        {
            allowUpdateLocationCoroutine = true;
            updateLocationCoroutine = StartCoroutine(UpdateLocation());
        }
    }

    private IEnumerator UpdateLocation()
    {
        for (;;)
        {
            OnLocationUpdate.Invoke(Input.location.lastData);
            yield return new WaitForSeconds(updateLocationDelayInSeconds);
        }
        // ReSharper disable once IteratorNeverReturns
    }
}