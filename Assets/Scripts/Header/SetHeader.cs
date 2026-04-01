//-----------------------------------------------------------------------
// <copyright file="SetHeader.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Mon Oct 17 2022</date>
//-----------------------------------------------------------------------


using UnityEngine;
using static UnityEngine.UI.Button;

[RequireComponent(typeof(Header))]
public class SetHeader : MonoBehaviour
{
    [SerializeField] private Header header;

    [SerializeField] private bool InitializeOnAwake;

    public bool HasSettingsButton;
    public ButtonClickedEvent SettingsEvent;

    public bool HasBackButton;
    public ButtonClickedEvent BackEvent;

    public bool HasMiddleElementButton;
    public ButtonClickedEvent MiddleElementEvent;

    public bool HasBagButton;
    public ButtonClickedEvent BagEvent;

    public bool HasReloadButton;
    public ButtonClickedEvent ReloadEvent;

    public Sprite AvatarSprite;

    [Range(0, 1)] public float Progress;

    public string TitleStr;
    public string SubtitleStr_1;
    public string SubtitleStr_2;

    private void Awake()
    {
        if (InitializeOnAwake)
            Actualize();
    }

    public void Actualize()
    {
        header.HasSettingsButton = HasSettingsButton;
        header.SettingsEvent = SettingsEvent;

        header.HasBackButton = HasBackButton;
        header.BackEvent = BackEvent;

        header.HasMiddleElementButton = HasMiddleElementButton;
        header.MiddleElementEvent = MiddleElementEvent;

        header.HasBagButton = HasBagButton;
        header.BagEvent = BagEvent;

        header.HasReloadButton = HasReloadButton;
        header.ReloadEvent = ReloadEvent;

        header.Avatar = AvatarSprite;
        header.Progress = Progress;
        header.Title = TitleStr;
        header.Subtitle_1 = SubtitleStr_1;
        header.Subtitle_2 = SubtitleStr_2;
    }

    public void SetRouteData(Route route)
    {
        header.Avatar = AvatarSprite = route.Character.Avatar;
        header.Title = TitleStr = route.Character.DisplayName;
        header.Subtitle_1 = SubtitleStr_1 = route.By;
        header.Subtitle_2 = SubtitleStr_2 = route.Theme;

        SetRouteProgression(route);
    }

    public void SetTitle(string text)
    {
        header.Title = TitleStr = text;
    }

    public void SetRouteProgression(Route route)
    {
        header.Progress = Progress = route.Progress;
    }
}