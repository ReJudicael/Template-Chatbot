//-----------------------------------------------------------------------
// <copyright file="SetChatMessageTyping.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Thu Oct 27 2022</date>
//-----------------------------------------------------------------------


using UnityEngine;

[RequireComponent(typeof(ChatMessageTyping))]
public class SetChatMessageTyping : ASetChatMessage<ChatMessageTyping>
{
    private static readonly int AnimParamSpeedMultiplier = Animator.StringToHash("SpeedMultiplier");

    public void Set(Character characterBot, float speedTypingAnimation, float durationAppearAnimation = 1.5f)
    {
        character = characterBot;

        chatMessage.Avatar = characterBot.Avatar;
        chatMessage.TypingAnimator.SetFloat(AnimParamSpeedMultiplier, speedTypingAnimation);
        
        if (durationAppearAnimation > 0f)
            ExecuteAnimationAppear(durationAppearAnimation);
    }
}