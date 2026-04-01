//-----------------------------------------------------------------------
// <copyright file="ListCharacters.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Mon Oct 24 2022</date>
//-----------------------------------------------------------------------


using UnityEngine;

[CreateAssetMenu(fileName = "ListCharacters", menuName = "TAVU/Character/ListCharacters", order = 2)]
public class ListCharacters : ScriptableObject
{
    [SerializeField] private Character[] characters;

    public Character[] Characters => characters;
}