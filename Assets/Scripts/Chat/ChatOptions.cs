//-----------------------------------------------------------------------
// <copyright file="ChatOptions.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Mon Oct 31 2022</date>
//-----------------------------------------------------------------------

using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class ChatOptions : MonoBehaviour
{
    [SerializeField] private LayoutElement layoutElementChatOptions;
    [SerializeField] private RectTransform optionsParent;
    [SerializeField] private SetButtonChatOption setButtonChatOptionPrefab;

    private readonly List<SetButtonChatOption> setButtonChatOptions = new();

    private bool isOpen;

    public void Clear()
    {
        foreach (var optionItem in setButtonChatOptions)
            Destroy(optionItem.gameObject);
        setButtonChatOptions.Clear();
    }

    public void AddOption(LocalizedText text, Settings.Localization currentLocalization, UnityAction onClick)
    {
        var buttonClickEvent = new Button.ButtonClickedEvent();
        buttonClickEvent.AddListener(onClick);

        var optionItem = Instantiate(setButtonChatOptionPrefab, optionsParent);
        optionItem.SetData(text, currentLocalization, buttonClickEvent);
        setButtonChatOptions.Add(optionItem);
    }

    public void Open()
    {
        isOpen = true;
        layoutElementChatOptions.DOMinSize(new Vector2(0f, optionsParent.rect.height), 0.5f);
    }

    public void Close()
    {
        isOpen = false;
        foreach (var optionItem in setButtonChatOptions)
            optionItem.DeactivateButton();

        layoutElementChatOptions.DOMinSize(Vector2.zero, 0.5f);
    }

    public void CloseAndClearImmediate()
    {
        isOpen = false;
        layoutElementChatOptions.minHeight = 0f;
        Clear();
    }
    
    public void UpdateLocalizedTextOptions(Settings.Localization localization)
    {
        if (!isOpen) return;

        foreach (var optionItem in setButtonChatOptions)
            optionItem.UpdateLocalizedText(localization);
    }
}