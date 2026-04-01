//-----------------------------------------------------------------------
// <copyright file="ChatMessageTyping.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Thu Oct 27 2022</date>
//-----------------------------------------------------------------------


using UnityEngine;

public class ChatMessageTyping : AChatMessage
{
    [SerializeField] private Animator typingAnimator;

    public Animator TypingAnimator => typingAnimator;
}