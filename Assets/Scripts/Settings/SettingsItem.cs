//-----------------------------------------------------------------------
// <copyright file="SettingsItem.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Mon Oct 17 2022</date>
//-----------------------------------------------------------------------


using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingsItem : MonoBehaviour
{
    public enum ESettingsType
    {
        Localization,
        SupportLink,
        ReadingSpeed
    }

    [SerializeField] private TextMeshProUGUI titleText;

    [SerializeField] private Image localizationFlagImg;

    [SerializeField] private Image supportLinkIconImg;

    [SerializeField] private TextMeshProUGUI readingSpeedNumberText;

    [SerializeField] private ToggleButton toggleButton;

    public string Title
    {
        get => titleText.text;
        set => titleText.text = value;
    }

    public Sprite LocalizationFlag
    {
        get => localizationFlagImg.sprite;
        set => localizationFlagImg.sprite = value;
    }

    public Sprite SupportLinkIcon
    {
        get => supportLinkIconImg.sprite;
        set => supportLinkIconImg.sprite = value;
    }

    public int ReadingSpeedNumber
    {
        get => short.Parse(readingSpeedNumberText.text);
        set => readingSpeedNumberText.text = value.ToString();
    }

    public ESettingsType SettingsType
    {
        set
        {
            switch (value)
            {
                case ESettingsType.Localization:
                    supportLinkIconImg.transform.parent.gameObject.SetActive(false);
                    localizationFlagImg.gameObject.SetActive(true);
                    return;
                case ESettingsType.SupportLink:
                    localizationFlagImg.gameObject.SetActive(false);
                    readingSpeedNumberText.gameObject.SetActive(false);
                    supportLinkIconImg.gameObject.SetActive(true);
                    return;
                case ESettingsType.ReadingSpeed:
                    localizationFlagImg.gameObject.SetActive(false);
                    supportLinkIconImg.gameObject.SetActive(false);
                    readingSpeedNumberText.gameObject.SetActive(true);
                    return;
            }
        }
    }

    public ToggleButton ToggleButton => toggleButton;
}