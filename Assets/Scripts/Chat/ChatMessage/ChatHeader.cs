//-----------------------------------------------------------------------
// <copyright file="ChatHeader.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Mon Oct 17 2022</date>
//-----------------------------------------------------------------------


using TMPro;
using UnityEngine;

public class ChatHeader : AChatMessage
{
    [SerializeField] private TextMeshProUGUI nameBotText;

    public string NameBot
    {
        get => nameBotText.text;
        set => nameBotText.text = value;
    }
}