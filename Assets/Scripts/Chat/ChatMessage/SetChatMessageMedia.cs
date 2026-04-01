//-----------------------------------------------------------------------
// <copyright file="SetChatMessageMedia.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Thu Oct 27 2022</date>
//-----------------------------------------------------------------------


using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(ChatMessageMedia))]
public class SetChatMessageMedia : ASetChatMessage<ChatMessageMedia>
{
    public void Set(Character characterBot, AMedia media, float durationAppearAnimation = 1.5f)
    {
        character = characterBot;

        chatMessage.Avatar = characterBot.Avatar;
        chatMessage.Preview = media.Preview;
        chatMessage.GifData = media.GifData;
        chatMessage.AspectMode = media.AspectMode;

        switch (media)
        {
            case ImageMedia i:
            {
                i.Unlock();
                chatMessage.Type = ChatMessageMedia.EMediaType.Image;

                var onClickEvent = new Button.ButtonClickedEvent();
                onClickEvent.AddListener(() => GameManager.Instance.OpenImageViewer(i));
                chatMessage.OnClickEvent = onClickEvent;

                break;
            }
            case ARMedia a:
            {
                a.Unlock();
                chatMessage.Type = ChatMessageMedia.EMediaType.AR;

                var onClickEvent = new Button.ButtonClickedEvent();
                onClickEvent.AddListener(() => { GameManager.Instance.OpenObjectScene(a); });
                chatMessage.OnClickEvent = onClickEvent;

                break;
            }
            case NavigationMedia:
            {
                chatMessage.Type = ChatMessageMedia.EMediaType.Navigation;

                var onClickEvent = new Button.ButtonClickedEvent();
                onClickEvent.AddListener(() =>
                {
                    Debug.Log("<b>SetChatMessageMedia</b>: Click on NavigationMedia - " + name);
                });
                chatMessage.OnClickEvent = onClickEvent;

                break;
            }
            case SimplyMedia:
            {
                chatMessage.Type = ChatMessageMedia.EMediaType.Simply;
                break;
            }
        }
        
        if (durationAppearAnimation > 0f)
            ExecuteAnimationAppear(durationAppearAnimation);
    }
}