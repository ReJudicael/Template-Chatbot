//-----------------------------------------------------------------------
// <copyright file="ListRoutes.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Mon Oct 17 2022</date>
//-----------------------------------------------------------------------


using UnityEngine;

[CreateAssetMenu(fileName = "ListRoutes", menuName = "TAVU/Route/ListRoutes", order = 2)]
public class ListRoutes : ScriptableObject
{
    [SerializeField] private Route[] routes;

    public Route[] Routes => routes;
}