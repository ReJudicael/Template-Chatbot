//-----------------------------------------------------------------------
// <copyright file="ChatMessageMedia.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Fri Oct 21 2022</date>
//-----------------------------------------------------------------------


using UnityEngine;
using UnityEngine.UI;

public class ChatMessageMedia : AChatMessage
{
    public enum EMediaType
    {
        Image,
        Navigation,
        AR,
        Simply
    }

    [SerializeField] private Image previewImg;

    [SerializeField] private AspectRatioFitter aspectRatioFitter;

    [SerializeField] private GifMaker gifMaker;

    [SerializeField] private Image iconImg;

    [SerializeField] private Button onClickButton;

    [SerializeField] private Sprite imagePreviewSprite;

    [SerializeField] private Sprite navigationSprite;

    [SerializeField] private Sprite arSprite;

    public Sprite Preview
    {
        get => previewImg.sprite;
        set => previewImg.SetSpriteAndAspectRatio(value, aspectRatioFitter);
    }

    public Button.ButtonClickedEvent OnClickEvent
    {
        get => onClickButton.onClick;
        set => onClickButton.onClick = value;
    }

    public EMediaType Type
    {
        set
        {
            var displayIcon = value != EMediaType.Simply;
            iconImg.gameObject.SetActive(displayIcon);
            if (displayIcon)
                switch (value)
                {
                    case EMediaType.Image:
                        iconImg.sprite = imagePreviewSprite;
                        return;
                    case EMediaType.Navigation:
                        iconImg.sprite = navigationSprite;
                        return;
                    case EMediaType.AR:
                        iconImg.sprite = arSprite;
                        return;
                }
        }
    }

    public GifData GifData
    {
        get => gifMaker.GifData;
        set => gifMaker.SetGifDataAndAspectRatio(value, aspectRatioFitter);
    }

    public AspectRatioFitter.AspectMode AspectMode
    {
        get => aspectRatioFitter.aspectMode;
        set
        {
            aspectRatioFitter.aspectMode = value;
            if (aspectRatioFitter.aspectMode == AspectRatioFitter.AspectMode.FitInParent)
                aspectRatioFitter.aspectRatio = 0.9f;
        }
    }
}