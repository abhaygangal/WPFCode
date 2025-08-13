using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Strxr.Trader.Common.Json
{
    public class UnixTicksDateTimeConverter : JsonConverter<DateTime?>
    {
        public override DateTime? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Number)
            {
                // Assuming the number is ticks since the Unix epoch
                long ticks = reader.GetInt64();
                DateTime utcDateTime = new DateTime(ticks, DateTimeKind.Utc);
                return utcDateTime.ToLocalTime();
            }

            if (reader.TokenType == JsonTokenType.Null)
            {
                return null;
            }

            throw new JsonException("Expected number for Unix ticks DateTime conversion.");
        }

        public override void Write(Utf8JsonWriter writer, DateTime? value, JsonSerializerOptions options)
        {
            if (value.HasValue)
            {
                // Convert the DateTime to UTC if it's not already
                DateTime utcDateTime = value.Value.Kind == DateTimeKind.Utc ? value.Value : value.Value.ToUniversalTime();
                // Get the ticks since the Unix epoch
                long ticks = utcDateTime.Ticks;
                writer.WriteNumberValue(ticks);
            }
        }
    }
}
