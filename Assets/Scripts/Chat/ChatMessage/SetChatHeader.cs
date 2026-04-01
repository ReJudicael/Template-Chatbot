//-----------------------------------------------------------------------
// <copyright file="SetChatHeader.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Mon Oct 17 2022</date>
//-----------------------------------------------------------------------


using UnityEngine;

[RequireComponent(typeof(ChatHeader))]
public class SetChatHeader : ASetChatMessage<ChatHeader>
{
    public void Set(Character characterBot)
    {
        character = characterBot;

        chatMessage.Avatar = characterBot.Avatar;
        chatMessage.NameBot = characterBot.DisplayName;

#if UNITY_EDITOR
        name = $"ChatHeader: {Character.DisplayName}";
#endif // UNITY_EDITOR
    }
}