//-----------------------------------------------------------------------
// <copyright file="OpenCloseEvent.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Mon Oct 17 2022</date>
//-----------------------------------------------------------------------


using Imunity.Internal;
using UnityEngine;
using UnityEngine.Events;

public class OpenCloseEvent : MonoBehaviour
{
    [SerializeField] private GameEventBool OnClickGameEvent;

    public UnityEvent OnOpenEvent;
    public UnityEvent OnCloseEvent;

    public bool IsOpen { get; private set; }

    private void Start()
    {
        OnOpen();
    }

    public void OnClick()
    {
        if (IsOpen)
            OnClose();
        else
            OnOpen();
    }

    public void OnClose()
    {
        OnCloseEvent?.Invoke();
        IsOpen = false;

        if (OnClickGameEvent != null)
            OnClickGameEvent.Raise(IsOpen);
    }

    public void OnOpen()
    {
        OnOpenEvent?.Invoke();
        IsOpen = true;

        if (OnClickGameEvent != null)
            OnClickGameEvent.Raise(IsOpen);
    }
}