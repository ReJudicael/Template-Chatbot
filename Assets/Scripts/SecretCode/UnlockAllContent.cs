//-----------------------------------------------------------------------
// <copyright file="UnlockAllContent.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Fri Oct 21 2022</date>
//-----------------------------------------------------------------------


using UnityEngine;

public class UnlockAllContent : MonoBehaviour, ISecretCode
{
    public void Raise()
    {
        var routes = GameManager.Instance.ListRoutes.Routes;
        foreach (var route in routes)
            route.Unlock();
    }
}