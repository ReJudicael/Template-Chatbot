//-----------------------------------------------------------------------
// <copyright file="Header.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Mon Oct 17 2022</date>
//-----------------------------------------------------------------------


using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.UI.Button;

public class Header : MonoBehaviour
{
    [SerializeField] private Button SettingsButton;

    [SerializeField] private Button BackButton;

    [SerializeField] private Button MiddleElementButton;

    [SerializeField] private Button BagButton;

    [SerializeField] private Button ReloadButton;

    [SerializeField] private Image AvatarImage;

    [SerializeField] private Image ProgressImage;

    [SerializeField] private TextMeshProUGUI TitleText;

    [SerializeField] private TextMeshProUGUI SubtitleText_1;

    [SerializeField] private TextMeshProUGUI SubtitleText_2;

    public bool HasSettingsButton
    {
        set => SettingsButton.gameObject.SetActive(value);
    }

    public bool HasBackButton
    {
        set => BackButton.gameObject.SetActive(value);
    }

    public bool HasMiddleElementButton
    {
        set => MiddleElementButton.enabled = value;
    }

    public bool HasBagButton
    {
        set => BagButton.gameObject.SetActive(value);
    }

    public bool HasReloadButton
    {
        set => ReloadButton.gameObject.SetActive(value);
    }

    public ButtonClickedEvent SettingsEvent
    {
        get => SettingsButton.onClick;
        set => SettingsButton.onClick = value;
    }

    public ButtonClickedEvent BackEvent
    {
        get => BackButton.onClick;
        set => BackButton.onClick = value;
    }

    public ButtonClickedEvent MiddleElementEvent
    {
        get => MiddleElementButton.onClick;
        set => MiddleElementButton.onClick = value;
    }

    public ButtonClickedEvent BagEvent
    {
        get => BagButton.onClick;
        set => BagButton.onClick = value;
    }

    public ButtonClickedEvent ReloadEvent
    {
        get => ReloadButton.onClick;
        set => ReloadButton.onClick = value;
    }

    public Sprite Avatar
    {
        get => AvatarImage.sprite;
        set
        {
            AvatarImage.transform.parent.gameObject.SetActive(value != null);
            AvatarImage.sprite = value;
        }
    }

    public string Title
    {
        get => TitleText.text;
        set
        {
            TitleText.gameObject.SetActive(!string.IsNullOrEmpty(value));
            TitleText.text = value;
        }
    }

    public string Subtitle_1
    {
        get => SubtitleText_1.text;
        set
        {
            SubtitleText_1.transform.parent.gameObject.SetActive(!string.IsNullOrEmpty(value));
            SubtitleText_1.text = value;
        }
    }

    public string Subtitle_2
    {
        get => SubtitleText_2.text;
        set
        {
            SubtitleText_2.gameObject.SetActive(!string.IsNullOrEmpty(value));
            SubtitleText_2.text = value;
        }
    }

    public float Progress
    {
        get => ProgressImage.fillAmount;
        set => ProgressImage.fillAmount = value;
    }
}