//-----------------------------------------------------------------------
// <copyright file="LocalizedTextConverter.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Mon Feb 20 2023</date>
//-----------------------------------------------------------------------


using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

public class LocalizedTextConverter : JsonConverter
{
    public override bool CanConvert(Type objectType)
    {
        return objectType == typeof(LocalizedText);
    }

    public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
    {
        var localizedText = new LocalizedText
        {
            texts = new Dictionary<string, string>()
        };

        var jsonObject = JObject.Load(reader);

        foreach (var property in jsonObject.Properties())
            localizedText.texts.Add(property.Name, property.Value.ToString());

        return localizedText;
    }

    public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
    {
        throw new NotImplementedException();
    }
}