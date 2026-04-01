//-----------------------------------------------------------------------
// <copyright file="SetRouteContentToChatBrief.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Mon Oct 17 2022</date>
//-----------------------------------------------------------------------


using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(ChatBrief))]
public class SetRouteContentToChatBrief : MonoBehaviour
{
    [SerializeField] private ChatBrief chatBrief;

    public Route Route { get; private set; }

    public bool IsFinish => Route.IsFinish;

    public void Set(Route r)
    {
        Route = r;

#if UNITY_EDITOR
        name = Route.name;
#endif // UNITY_EDITOR

        chatBrief.Avatar = Route.Character.Avatar;
        chatBrief.AvatarName = Route.Character.DisplayName;

        chatBrief.SubtitleBy = Route.By;
        chatBrief.SubtitleTheme = Route.Theme;
        chatBrief.ShowThemeGO = !string.IsNullOrEmpty(Route.By);
        chatBrief.StartTo = null;

        if (Route.CanProgress)
        {
            var onClickEvent = new Button.ButtonClickedEvent();
            onClickEvent.AddListener(() => GameManager.Instance.OpenChatRoute(Route));
            chatBrief.OnClickEvent = onClickEvent;
        }
        else
        {
            chatBrief.HideProgress();

            if (Route.HasURL)
            {
                var onClickEvent = new Button.ButtonClickedEvent();
                onClickEvent.AddListener(() => Application.OpenURL(Route.URL));
                chatBrief.OnClickEvent = onClickEvent;
            }
        }

        Actualize();
    }

    public void Actualize()
    {
        if (IsFinish)
        {
            chatBrief.SetFinish();
            return;
        }

        chatBrief.Notification = Route.Notification;
        chatBrief.Progress = Route.Progress;
    }

    public void ActualizeDistanceBetweenLocations()
    {
        chatBrief.StartTo = Route.DistanceInMeters < 1000
            ? $"{Route.DistanceInMeters} m"
            : $"{Route.DistanceInMeters / 1000} km";
    }
}