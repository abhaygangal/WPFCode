using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Strxr.Trader.Common.Json
{
    public class BooleanYNConverter: JsonConverter<bool>
    {
        public override bool Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            switch (reader.TokenType)
            {
                case JsonTokenType.Null:
                    return false;
                case JsonTokenType.String:
                {
                    var value = reader.GetString();
                    switch (value)
                    {
                        case null:
                            return false;
                        case "Y":
                            return true;
                        case "N":
                            return false;
                    }
                    break;
                }
            }

            throw new JsonException($"Invalid value for boolean conversion: {reader.TokenType}");
        }

        public override void Write(Utf8JsonWriter writer, bool value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value ? "Y" : "N");
        }
    }
}
