//-----------------------------------------------------------------------
// <copyright file="LocalizedText.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Mon Feb 20 2023</date>
//-----------------------------------------------------------------------


using System;
using System.Collections.Generic;
using System.Linq;

[Serializable]
public class LocalizedText
{
    public Dictionary<string, string> texts;

    public string GetLocalizedString(string locale)
    {
        if (texts == null)
            return null;

        if (texts.ContainsKey(locale))
            return texts[locale];

        var firstNonNullText = texts.Values.FirstOrDefault(t => !string.IsNullOrEmpty(t));
        return $"<b>Translation is missing:</b>\n{firstNonNullText}";
    }

    public bool IsNull()
    {
        return texts == null || texts.Count == 0;
    }
}