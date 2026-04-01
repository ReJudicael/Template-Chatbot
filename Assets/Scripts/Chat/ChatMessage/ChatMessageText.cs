//-----------------------------------------------------------------------
// <copyright file="ChatMessageText.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Thu Oct 27 2022</date>
//-----------------------------------------------------------------------


using Kyub.EmojiSearch.UI;
using UnityEngine;

public class ChatMessageText : AChatMessage
{
    [SerializeField] private TMP_EmojiTextUGUI text;

    public string Text
    {
        get => text.text;
        set => text.text = value;
    }
}