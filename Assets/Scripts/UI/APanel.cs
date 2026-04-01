//-----------------------------------------------------------------------
// <copyright file="APanel.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Mon Oct 17 2022</date>
//-----------------------------------------------------------------------


using UnityEngine;
using UnityEngine.Events;

public class APanel : MonoBehaviour
{
    [SerializeField] protected UnityEvent onOpenScreenAction;

    [SerializeField] protected UnityEvent onCloseScreenAction;

    public void OnEnable()
    {
        onOpenScreenAction?.Invoke();
    }

    public void OnDisable()
    {
        onCloseScreenAction?.Invoke();
    }

    public void Open()
    {
        if (!gameObject.activeSelf)
            gameObject.SetActive(true);
    }

    public virtual void Close()
    {
        gameObject.SetActive(false);
    }

    public void GoToScreen(APanel panel)
    {
        Close();
        panel.Open();
    }
}