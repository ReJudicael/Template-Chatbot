//-----------------------------------------------------------------------
// <copyright file="BagCellItem.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Mon Oct 17 2022</date>
//-----------------------------------------------------------------------


using UnityEngine;
using UnityEngine.UI;

public class BagCellItem : MonoBehaviour
{
    [SerializeField] private Image previewImg;

    [SerializeField] private AspectRatioFitter aspectRatioFitter;

    [SerializeField] private GifMaker gifMaker;

    [SerializeField] private Button onClickButton;

    [SerializeField] private GameObject lockGO;

    [SerializeField] private GameObject icon3D;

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

    public bool Unlocked
    {
        get => !lockGO.activeSelf;
        set
        {
            lockGO.SetActive(!value);
            previewImg.gameObject.SetActive(value);
        }
    }

    public bool Is3D
    {
        get => icon3D.activeSelf;
        set => icon3D.SetActive(value);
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