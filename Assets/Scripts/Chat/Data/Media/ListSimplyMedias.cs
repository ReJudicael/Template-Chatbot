//-----------------------------------------------------------------------
// <copyright file="ListSimplyMedias.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Mon Oct 24 2022</date>
//-----------------------------------------------------------------------


using UnityEngine;

[CreateAssetMenu(fileName = "ListSimplyMedias", menuName = "TAVU/Media/ListSimplyMedias", order = 3)]
public class ListSimplyMedias : ScriptableObject
{
    [SerializeField] private SimplyMedia[] simplyMedias;

    public SimplyMedia[] SimplyMedias => simplyMedias;
}