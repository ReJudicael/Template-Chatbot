//-----------------------------------------------------------------------
// <copyright file="GifMaker.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Wed Oct 19 2022</date>
//-----------------------------------------------------------------------


using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class GifMaker : MonoBehaviour
{
    [SerializeField] private Image image;

    public GifData GifData;
    public bool Loop;
    public bool Stop;

    private int m_Index;
    private float m_Time;

    private Sprite[] Frames => GifData.Frames;

    private void Update()
    {
        if (Stop) return;

        m_Time += Time.deltaTime;

        m_Index = (int)(m_Time * GifData.FramesPerSecond) % Frames.Length;
        image.sprite = Frames[m_Index];

        if (!Loop && m_Index >= Frames.Length - 1)
            Stop = true;
    }

    private void SetAspectRatio(AspectRatioFitter aspectRatioFitter)
    {
        image.preserveAspect = true;
        aspectRatioFitter.aspectRatio = Frames[0].GetAspectRatio();
    }

    public void SetGifDataAndAspectRatio(GifData data, AspectRatioFitter aspectRatioFitter)
    {
        enabled = data != null;
        if (enabled)
        {
            GifData = data;
            SetAspectRatio(aspectRatioFitter);
        }
    }
}