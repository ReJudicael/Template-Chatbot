//-----------------------------------------------------------------------
// <copyright file="GenerateSettings.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Mon Oct 17 2022</date>
//-----------------------------------------------------------------------


using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class SettingsManager : MonoBehaviour
{
    [SerializeField] private SettingsItem settingsItemPrefab;

    [SerializeField] private SettingsCategoryGroup localizationSettingsCategoryGroup;

    [SerializeField] private SettingsCategoryGroup readingSpeedCategoryGroup;

    [SerializeField] private SettingsCategoryGroup supportContactCategoryGroup;

    [SerializeField] private TMP_InputField secretCodeInputField;

    private Settings settings;

    private void Awake()
    {
        settings = GameManager.Instance.Settings;
    }

    private void Start()
    {
        GenerateLocalizationSettings();
        GenerateReadingSpeedSettings();
        GenerateSupportContactSettings();
        TestSecretCode();
    }

#if UNITY_EDITOR
    private Dictionary<SettingsItem, Settings.Localization> localizationsItems = new();

    private void OnEnable()
    {
        settings.OnSelectedLocaleChanged += OnSelectedLocaleChanged;
    }

    private void OnDisable()
    {
        settings.OnSelectedLocaleChanged -= OnSelectedLocaleChanged;
    }

    private void OnSelectedLocaleChanged(Settings.Localization localization)
    {
        foreach (var localizationItem in localizationsItems)
        {
            if (localization == localizationItem.Value)
                localizationItem.Key.ToggleButton.Select();
        }
    }
#endif // UNITY_EDITOR

    private void GenerateLocalizationSettings()
    {
        foreach (var localization in settings.Localizations)
        {
            var localizationOption = Instantiate(settingsItemPrefab,
                localizationSettingsCategoryGroup.GroupSettingsItem.transform);
            localizationOption.Title = localization.Name;

#if UNITY_EDITOR
            localizationOption.name = localizationOption.Title;
            
            localizationsItems.Add(localizationOption, localization);
#endif // UNITY_EDITOR

            localizationOption.LocalizationFlag = localization.Flag;
            localizationOption.SettingsType = SettingsItem.ESettingsType.Localization;

            var setLocaleEvent = new UnityEvent();
            setLocaleEvent.AddListener(() => { settings.CurrentLocalization = localization; });
            localizationOption.ToggleButton.Event = setLocaleEvent;

            localizationOption.ToggleButton.GroupSettingsItem = localizationSettingsCategoryGroup.GroupSettingsItem;
            if (settings.CurrentLocalization == localization)
                localizationOption.ToggleButton.Select();
        }
    }

    private void GenerateReadingSpeedSettings()
    {
        var index = 1;
        foreach (var readingSpeed in settings.ReadingSpeeds)
        {
            var readingSpeedOption =
                Instantiate(settingsItemPrefab, readingSpeedCategoryGroup.GroupSettingsItem.transform);
            readingSpeedOption.Title = readingSpeed.Name;

#if UNITY_EDITOR
            readingSpeedOption.name = readingSpeedOption.Title;
#endif // UNITY_EDITOR

            readingSpeedOption.ReadingSpeedNumber = index++;
            readingSpeedOption.SettingsType = SettingsItem.ESettingsType.ReadingSpeed;

            var setReadingSpeedEvent = new UnityEvent();
            setReadingSpeedEvent.AddListener(() => { settings.CurrentReadingSpeed = readingSpeed; });
            readingSpeedOption.ToggleButton.Event = setReadingSpeedEvent;

            readingSpeedOption.ToggleButton.GroupSettingsItem = readingSpeedCategoryGroup.GroupSettingsItem;
            if (settings.CurrentReadingSpeed == readingSpeed)
                readingSpeedOption.ToggleButton.Select();
        }
    }

    private void GenerateSupportContactSettings()
    {
        foreach (var supportLink in settings.SupportLinks)
        {
            var supportLinkOption =
                Instantiate(settingsItemPrefab, supportContactCategoryGroup.GroupSettingsItem.transform);
            supportLinkOption.Title = supportLink.Name;

#if UNITY_EDITOR
            supportLinkOption.name = supportLinkOption.Title;
#endif // UNITY_EDITOR

            supportLinkOption.SupportLinkIcon = supportLink.Icon;
            supportLinkOption.ToggleButton.DontSelect = true;

            supportLinkOption.SettingsType = SettingsItem.ESettingsType.SupportLink;

            var openURLEvent = new UnityEvent();
            openURLEvent.AddListener(() => { Application.OpenURL(supportLink.Link); });
            supportLinkOption.ToggleButton.Event = openURLEvent;
        }
    }

    private void TestSecretCode()
    {
        secretCodeInputField.onEndEdit.AddListener(code =>
        {
            var upperCode = code.ToUpper();
            var secretCode = settings.SecretCodes.FirstOrDefault(x => x.Code.ToUpper() == upperCode);
            if (secretCode != null)
            {
                secretCode.Event.Raise(upperCode);
                secretCodeInputField.text = "";
#if UNITY_EDITOR
                Debug.Log($"<b>Settings-Event:</b> Raise <b>{upperCode}</b> event!");
#endif // UNITY_EDITOR
            }
        });
    }
}