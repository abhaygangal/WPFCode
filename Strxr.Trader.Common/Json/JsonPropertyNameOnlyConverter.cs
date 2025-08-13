using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Strxr.Trader.Common.Json
{
    public class JsonPropertyNameOnlyConverter<T> : JsonConverter<T>
    {
        public override T? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions? options)
        {
            // Use the default deserializer to read the JSON
            return JsonSerializer.Deserialize<T>(ref reader, options);
        }

        public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
        {
            writer.WriteStartObject();

            var properties = value.GetType().GetProperties()
                .Where(p => p.GetCustomAttribute<JsonPropertyNameAttribute>() != null);

            foreach (var property in properties)
            {
                var propertyValue = property.GetValue(value);
                var propertyName = property.GetCustomAttribute<JsonPropertyNameAttribute>().Name;

                writer.WritePropertyName(propertyName);
                JsonSerializer.Serialize(writer, propertyValue, propertyValue?.GetType() ?? typeof(object), options);
            }

            writer.WriteEndObject();
        }
    }
}
