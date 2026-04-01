//-----------------------------------------------------------------------
// <copyright file="ARMedia.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Mon Oct 17 2022</date>
//-----------------------------------------------------------------------


using UnityEngine;

[CreateAssetMenu(fileName = "ARMedia", menuName = "TAVU/Media/AR", order = 1)]
public class ARMedia : ABagMedia
{
    [SerializeField] private GameObject prefab3D;

    public GameObject Prefab3D => prefab3D;
}