//-----------------------------------------------------------------------
// <copyright file="Scene3DManager.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Wed Oct 26 2022</date>
//-----------------------------------------------------------------------


using UnityEngine;
using UnityEngine.SceneManagement;

public class Scene3DManager : Singleton<Scene3DManager>
{
    [SerializeField] private CameraTarget cameraTarget;

    [SerializeField] private SetHeader header;

    private ARMedia arMedia;

    public void Setup3DScene(ARMedia media)
    {
        arMedia = media;

        header.SetTitle(arMedia.Title);

        var prefab = Instantiate(arMedia.Prefab3D, Vector3.zero, Quaternion.identity);
        cameraTarget.Setup(prefab.transform);
    }

    public void OnBackHeader()
    {
        SceneManager.LoadSceneAsync(1);
    }
}