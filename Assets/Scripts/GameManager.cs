//-----------------------------------------------------------------------
// <copyright file="GameManager.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Mon Oct 17 2022</date>
//-----------------------------------------------------------------------


using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-1)]
public class GameManager : Singleton<GameManager>
{
    [SerializeField] private ListRoutes listRoutes;

    [SerializeField] private ListCharacters listCharacters;

    [SerializeField] private ListSimplyMedias listSimplyMedias;

    [SerializeField] private ListEvents listEvents;

    [SerializeField] private Settings settings;

    [SerializeField] private SetMediaToImageViewer imageViewer;

    [SerializeField] private OpenChatPage openChatPage;

    public ListRoutes ListRoutes => listRoutes;
    public ListCharacters ListCharacters => listCharacters;
    public ListSimplyMedias ListSimplyMedias => listSimplyMedias;
    public ListEvents ListEvents => listEvents;
    public Settings Settings => settings;

    protected override void OnAwake()
    {
        base.OnAwake();

        settings.Load();
    }

    public void OpenImageViewer(ImageMedia imageMedia)
    {
        imageViewer.OpenImageMediaPanel(imageMedia);
    }

    public void OpenObjectScene(ARMedia aRMedia)
    {
        if (settings.ARSupported)
            OpenARScene(aRMedia);
        else
            Open3DScene(aRMedia);
    }

    private void Open3DScene(ARMedia aRMedia)
    {
        var asyncLoadScene = SceneManager.LoadSceneAsync(2);
        asyncLoadScene.completed += _ => { Scene3DManager.Instance.Setup3DScene(aRMedia); };
    }

    private void OpenARScene(ARMedia aRMedia)
    {
        var asyncLoadScene = SceneManager.LoadSceneAsync(3);
        asyncLoadScene.completed += _ => { SceneARManager.Instance.SetupARScene(aRMedia); };
    }

    public void OpenChatRoute(Route route)
    {
        openChatPage.OpenChat(route);
    }
}