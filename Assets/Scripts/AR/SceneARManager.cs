//-----------------------------------------------------------------------
// <copyright file="SceneARManager.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Wed Oct 26 2022</date>
//-----------------------------------------------------------------------


using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneARManager : Singleton<SceneARManager>
{
    [SerializeField] private ARTapToPlace aRTapToPlace;

    [SerializeField] private SetHeader header;

    private ARMedia arMedia;

    public void SetupARScene(ARMedia media)
    {
        arMedia = media;

        header.SetTitle(arMedia.Title);

        var prefab = Instantiate(arMedia.Prefab3D, Vector3.zero, Quaternion.identity);
        aRTapToPlace.Setup(prefab);
    }

    public void OnBackHeader()
    {
        SceneManager.LoadSceneAsync(1);
    }
}