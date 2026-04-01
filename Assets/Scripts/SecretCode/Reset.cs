//-----------------------------------------------------------------------
// <copyright file="Reset.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Mon Oct 17 2022</date>
//-----------------------------------------------------------------------


using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Reset : MonoBehaviour, ISecretCode
{
    public void Raise()
    {
        PlayerPrefs.DeleteAll();
        SceneManager.LoadScene(0);

        foreach (var route in GameManager.Instance.ListRoutes.Routes)
        {
            File.Delete(route.ChatSaveLocation);
            File.Delete(route.VarSaveLocation);
        }
    }
}