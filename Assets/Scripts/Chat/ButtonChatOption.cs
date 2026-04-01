//-----------------------------------------------------------------------
// <copyright file="ChatOptions.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Mon Oct 31 2022</date>
//-----------------------------------------------------------------------


using Kyub.EmojiSearch.UI;
using UnityEngine;
using UnityEngine.UI;

public class ButtonChatOption : MonoBehaviour
{
    [SerializeField] private TMP_EmojiTextUGUI optionText;

    [SerializeField] private Button optionButton;

    public string Text
    {
        get => optionText.text;
        set => optionText.text = value;
    }

    public Button.ButtonClickedEvent Event
    {
        get => optionButton.onClick;
        set => optionButton.onClick = value;
    }
    
    public bool Interactable
    {
        get => optionButton.interactable;
        set => optionButton.interactable = value;
    }
}