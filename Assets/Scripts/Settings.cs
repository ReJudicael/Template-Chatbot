//-----------------------------------------------------------------------
// <copyright file="Settings.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Mon Oct 17 2022</date>
//-----------------------------------------------------------------------


using System;
using System.Collections.Generic;
using System.Linq;
using ARSupportCheck;
using Imunity.Internal;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.ResourceManagement.AsyncOperations;

[CreateAssetMenu(fileName = "Settings", menuName = "TAVU/Settings", order = 100)]
public class Settings : ScriptableObject, IPlayerPrefs
{
    [SerializeField] private Localization[] localizations;
    [SerializeField] private ReadingSpeed[] readingSpeeds;
    [SerializeField] private SupportLink[] supportLinks;
    [SerializeField] private SecretCode[] secretCodes;

    [SerializeField] private int defaultReadingSpeedIndex = 1;

    private Localization currentLocalization;
    private ReadingSpeed currentReadingSpeed;
    private bool forceARSupported;

    public Localization[] Localizations => localizations;
    public ReadingSpeed[] ReadingSpeeds => readingSpeeds;
    public SupportLink[] SupportLinks => supportLinks;
    public SecretCode[] SecretCodes => secretCodes;
    
    public event Action<Localization> OnSelectedLocaleChanged;
    
    public Localization CurrentLocalization
    {
        get => currentLocalization;
        set
        {
            currentLocalization = value;
            LocalizationSettings.SelectedLocale =
                LocalizationSettings.AvailableLocales.GetLocale(currentLocalization.Locale);
            OnSelectedLocaleChanged?.Invoke(currentLocalization);
        }
    }

#if UNITY_EDITOR
    private void OnEnable()
    {
        LocalizationSettings.SelectedLocaleChanged += OnSelectedLocaleChangedEditor;
    }

    private void OnDisable()
    {
        LocalizationSettings.SelectedLocaleChanged -= OnSelectedLocaleChangedEditor;
    }

    private void OnSelectedLocaleChangedEditor(Locale obj)
    {
        CurrentLocalization = localizations.First(x =>
            x.Locale.Equals(obj.Identifier.Code));
    }
#endif // UNITY_EDITOR
    
    public ReadingSpeed CurrentReadingSpeed
    {
        get => currentReadingSpeed;
        set
        {
            currentReadingSpeed = value;
            PlayerPrefs.SetInt("Settings_ReadingSpeed", Array.IndexOf(readingSpeeds, CurrentReadingSpeed));
        }
    }

    public bool ForceARSupported
    {
        get => forceARSupported;
        set
        {
            forceARSupported = value;
            PlayerPrefs.SetInt("Settings_ForceARSupported", forceARSupported ? 1 : 0);
        }
    }

    public bool ARSupported => ForceARSupported && ARSupportChecker.IsSupported();

    public void Load()
    {
        currentLocalization =  localizations.First(x => x.Locale.Equals(PlayerPrefs.GetString("selected-locale", "en")));
        currentReadingSpeed = readingSpeeds[PlayerPrefs.GetInt("Settings_ReadingSpeed", defaultReadingSpeedIndex)];
        forceARSupported = PlayerPrefs.GetInt("Settings_ForceARSupported", 1) != 0;
    }

    [Serializable]
    public class Localization
    {
        public string Name;
        public Sprite Flag;
        public string Locale;
    }

    [Serializable]
    public class ReadingSpeed
    {
        public string Name;
        public float TypingDelayPerCharacter;
        public float IntervalTimeBetweenMessages;
        public float AnimationAppearDuration;
    }

    [Serializable]
    public class SupportLink
    {
        public Sprite Icon;
        public string Name;
        public string Link;
    }

    [Serializable]
    public class SecretCode
    {
        [Tooltip("Character Limit = 8")] public string Code;

        public GameEventString Event;
    }
}