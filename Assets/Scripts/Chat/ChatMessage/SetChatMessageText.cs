//-----------------------------------------------------------------------
// <copyright file="SetChatMessageText.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Thu Oct 27 2022</date>
//-----------------------------------------------------------------------


using System;
using UnityEngine;

[RequireComponent(typeof(ChatMessageText))]
public class SetChatMessageText : ASetChatMessage<ChatMessageText>
{
    private LocalizedText localizedText;
    
    public void Set(Character characterBot, LocalizedText text, Settings.Localization currentLocalization, float durationAppearAnimation = 1.5f)
    {
        localizedText = text;
        character = characterBot;
        chatMessage.Avatar = characterBot.Avatar;

        UpdateLocalizedText(currentLocalization);
        
        if (durationAppearAnimation > 0f)
            ExecuteAnimationAppear(durationAppearAnimation);
    }

    public void UpdateLocalizedText(Settings.Localization localization)
    {
        chatMessage.Text = localizedText.GetLocalizedString(localization.Locale);
        
#if UNITY_EDITOR
        name = $"{character.NameCode}: {chatMessage.Text}";
#endif // UNITY_EDITOR
    }
}