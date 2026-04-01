//-----------------------------------------------------------------------
// <copyright file="ChatDefinedAttachmentConverter.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Mon Feb 20 2023</date>
//-----------------------------------------------------------------------


using System;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

public class ChatDefinedAttachmentConverter : JsonConverter
{
    public override bool CanConvert(Type objectType)
    {
        return objectType == typeof(ChatDefinedAttachment);
    }

    public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
    {
        if (reader.TokenType == JsonToken.Null)
            return null;

        var jObject = JObject.Load(reader);

        var source = jObject.Properties().Select(p => p.Name).FirstOrDefault();
        var name = jObject.Value<string>(source);

        return new ChatDefinedAttachment
        {
            source = source,
            name = name
        };
    }
    
    public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
    {
        throw new NotImplementedException();
    }
}