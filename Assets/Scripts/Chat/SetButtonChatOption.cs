//-----------------------------------------------------------------------
// <copyright file="SetButtonChatOption.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Mon Oct 31 2022</date>
//-----------------------------------------------------------------------


using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(ButtonChatOption))]
public class SetButtonChatOption : MonoBehaviour
{
    [SerializeField] private ButtonChatOption buttonChatOption;
    private LocalizedText localizedText;
    
    public void SetData(LocalizedText text, Settings.Localization currentLocalization, Button.ButtonClickedEvent onClick)
    {
        localizedText = text;
        buttonChatOption.Event = onClick;
        UpdateLocalizedText(currentLocalization);
    }

    public void DeactivateButton()
    {
        buttonChatOption.Interactable = false;
    }

    public void UpdateLocalizedText(Settings.Localization localization)
    {
        buttonChatOption.Text = localizedText.GetLocalizedString(localization.Locale);
#if UNITY_EDITOR
        name = buttonChatOption.Text;
#endif // UNITY_EDITOR
    }
}