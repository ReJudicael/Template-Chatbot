//-----------------------------------------------------------------------
// <copyright file="ForceARSupported.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Mon Oct 31 2022</date>
//-----------------------------------------------------------------------


using UnityEngine;

public class ForceARSupported : MonoBehaviour, ISecretCode
{
    public void Raise(bool value)
    {
        GameManager.Instance.Settings.ForceARSupported = value;
    }
}