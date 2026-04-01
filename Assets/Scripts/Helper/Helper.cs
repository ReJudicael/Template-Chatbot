//-----------------------------------------------------------------------
// <copyright file="Helper.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Sun Oct 23 2022</date>
//-----------------------------------------------------------------------


using System;
using UnityEngine;
using UnityEngine.UI;

public static class Helper
{
    public static float GetAspectRatio(this Sprite sprite)
    {
        return sprite.bounds.size.x / sprite.bounds.size.y;
    }

    public static void SetSpriteAndAspectRatio(this Image image, Sprite value, AspectRatioFitter aspectRatioFitter)
    {
        if (value == null) return;

        image.sprite = value;
        image.preserveAspect = true;
        aspectRatioFitter.aspectRatio = image.sprite.GetAspectRatio();
    }
    
    public static void SetOffsetSiblingIndex(this Transform transform, int offset)
    {
        transform.SetSiblingIndex(transform.GetSiblingIndex() + offset);
    }
}