//-----------------------------------------------------------------------
// <copyright file="ImageViewer.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Mon Oct 17 2022</date>
//-----------------------------------------------------------------------


using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ImageViewer : MonoBehaviour
{
    [SerializeField] private SetHeader header;

    [SerializeField] private Image previewImage;

    [SerializeField] private GifMaker gifMaker;

    [SerializeField] private TextMeshProUGUI descriptionText;

    [SerializeField] private Sprite unknownSprite;

    public string HeaderTitle
    {
        get => header.TitleStr;
        set => header.SetTitle(value);
    }

    public Sprite Preview
    {
        get => previewImage.sprite;
        set
        {
            previewImage.sprite = value == null ? unknownSprite : value;
            previewImage.preserveAspect = true;
        }
    }

    public string Description
    {
        get => descriptionText.text;
        set => descriptionText.text = value;
    }

    public GifData GifData
    {
        get => gifMaker.GifData;
        set
        {
            gifMaker.enabled = value != null;
            gifMaker.GifData = value;
        }
    }
}