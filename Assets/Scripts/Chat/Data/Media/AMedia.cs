//-----------------------------------------------------------------------
// <copyright file="AMedia.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Mon Oct 24 2022</date>
//-----------------------------------------------------------------------


using UnityEngine;
using UnityEngine.UI;

public abstract class AMedia : ScriptableObject
{
    [SerializeField] protected string title;

    [SerializeField] protected Sprite preview;

    [SerializeField] protected GifData gifData;

    [SerializeField] private bool fitInParent;

    public string Title => title;
    public Sprite Preview => preview;
    public GifData GifData => gifData;

    public AspectRatioFitter.AspectMode AspectMode => fitInParent
        ? AspectRatioFitter.AspectMode.FitInParent
        : AspectRatioFitter.AspectMode.EnvelopeParent;
}