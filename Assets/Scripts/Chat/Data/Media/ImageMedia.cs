//-----------------------------------------------------------------------
// <copyright file="ImageMedia.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Mon Oct 17 2022</date>
//-----------------------------------------------------------------------


using UnityEngine;

[CreateAssetMenu(fileName = "ImageMedia", menuName = "TAVU/Media/Image", order = 1)]
public class ImageMedia : ABagMedia
{
    [SerializeField] [TextArea(10, 30)] private string description;

    public string Description => description;
}