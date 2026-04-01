//-----------------------------------------------------------------------
// <copyright file="GifData.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Wed Oct 19 2022</date>
//-----------------------------------------------------------------------


using UnityEngine;

[CreateAssetMenu(fileName = "Gif", menuName = "Imunity/Gif", order = 2)]
public class GifData : ScriptableObject
{
    [SerializeField] private int framesPerSecond = 10;

    [SerializeField] private Sprite[] frames;

    public int FramesPerSecond => framesPerSecond;
    public Sprite[] Frames => frames;
}