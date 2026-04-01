//-----------------------------------------------------------------------
// <copyright file="ChatBrief.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Mon Oct 17 2022</date>
//-----------------------------------------------------------------------


using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChatBrief : MonoBehaviour
{
    [SerializeField] private Image avatarImage;

    [SerializeField] private GameObject notificationGO;

    [SerializeField] private TextMeshProUGUI avatarNameText;

    [SerializeField] private TextMeshProUGUI subtitleThemeText;

    [SerializeField] private TextMeshProUGUI subtitleByText;

    [SerializeField] private TextMeshProUGUI startToText;

    [SerializeField] private GameObject subtitleThemeGO;

    [SerializeField] private GameObject markZoneONGO;

    [SerializeField] private GameObject markZoneOFFGO;

    [SerializeField] private Button onClickButton;

    [SerializeField] private Image progressBarFilled;

    public Sprite Avatar
    {
        get => avatarImage.sprite;
        set => avatarImage.sprite = value;
    }

    public bool Notification
    {
        get => notificationGO.activeSelf;
        set => notificationGO.SetActive(value);
    }

    public string AvatarName
    {
        get => avatarNameText.text;
        set => avatarNameText.text = value;
    }

    public string SubtitleBy
    {
        get => subtitleByText.text;
        set
        {
            subtitleByText.transform.parent.gameObject.SetActive(!string.IsNullOrEmpty(value));
            subtitleByText.text = value;
        }
    }

    public string SubtitleTheme
    {
        get => subtitleThemeText.text;
        set
        {
            subtitleThemeText.transform.parent.gameObject.SetActive(!string.IsNullOrEmpty(value));
            subtitleThemeText.text = value;
        }
    }

    public string StartTo
    {
        get => startToText.text;
        set
        {
            var isEmpty = string.IsNullOrEmpty(value);
            startToText.transform.parent.gameObject.SetActive(!isEmpty);
            markZoneOFFGO.SetActive(isEmpty);
            startToText.text = value;
        }
    }

    public Button.ButtonClickedEvent OnClickEvent
    {
        get => onClickButton.onClick;
        set => onClickButton.onClick = value;
    }

    public float Progress
    {
        get => progressBarFilled.fillAmount;
        set => progressBarFilled.fillAmount = value;
    }

    public bool ShowThemeGO
    {
        get => subtitleThemeGO.activeSelf;
        set => subtitleThemeGO.SetActive(value);
    }

    public void HideProgress()
    {
        progressBarFilled.transform.parent.gameObject.SetActive(false);
        markZoneONGO.SetActive(false);
        markZoneOFFGO.SetActive(false);
    }

    public void SetFinish()
    {
        startToText.transform.parent.gameObject.SetActive(false);
        markZoneOFFGO.SetActive(false);
        markZoneONGO.SetActive(true);

        Progress = 1f;
        Notification = false;
    }
}