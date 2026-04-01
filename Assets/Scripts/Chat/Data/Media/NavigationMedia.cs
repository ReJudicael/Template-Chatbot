//-----------------------------------------------------------------------
// <copyright file="NavigationMedia.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Mon Oct 24 2022</date>
//-----------------------------------------------------------------------


using TAVU;
using UnityEngine;

[CreateAssetMenu(fileName = "NavigationMedia", menuName = "TAVU/Media/Navigation", order = 2)]
public class NavigationMedia : AMedia
{
    [SerializeField] private Location location;

    public Location Location => location;
}