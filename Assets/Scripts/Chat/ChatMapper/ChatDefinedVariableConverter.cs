using System;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

public class ChatDefinedVariableConverter : JsonConverter
{
    public override bool CanConvert(Type objectType)
    {
        return objectType == typeof(ChatDefinedVariable);
    }

    public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
    {
        var obj = JObject.Load(reader);
        var prop = obj.Properties().FirstOrDefault();

        if (prop == null)
            return null;

        return new ChatDefinedVariable
        {
            variableName = prop.Name,
            expression = (string)prop.Value
        };
    }

    public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
    {
        throw new NotImplementedException();
    }
}