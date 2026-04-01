//-----------------------------------------------------------------------
// <copyright file="ListEvents.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Fri Feb 24 2022</date>
//-----------------------------------------------------------------------


using UnityEngine;
using Imunity.Internal;

[CreateAssetMenu(fileName = "ListEvents", menuName = "TAVU/Event/ListEvents", order = 1)]
public class ListEvents : ScriptableObject
{
    [SerializeField] private GameEventString[] events;

    public GameEventString[] Events => events;
}