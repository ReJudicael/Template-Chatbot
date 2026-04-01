//-----------------------------------------------------------------------
// <copyright file="AChatMessage.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Fri Oct 28 2022</date>
//-----------------------------------------------------------------------


using UnityEngine;
using UnityEngine.UI;

public abstract class AChatMessage : MonoBehaviour
{
    [SerializeField] private Image avatarImg;
    [SerializeField] private Transform animationScaleTransform;

    public Sprite Avatar
    {
        get => avatarImg.sprite;
        set => avatarImg.sprite = value;
    }

    public bool ActiveAvatar
    {
        get => avatarImg.enabled;
        set => avatarImg.enabled = value;
    }

    public Transform AnimationScaleTransform => animationScaleTransform;
}