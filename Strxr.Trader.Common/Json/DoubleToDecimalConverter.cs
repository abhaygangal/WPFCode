using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Strxr.Trader.Common.Helpers;

namespace Strxr.Trader.Common.Json
{
    public class DoubleToDecimalConverter : JsonConverter<decimal?>
    {
        public override decimal? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            switch (reader.TokenType)
            {
                case JsonTokenType.Null:
                    return null;
                case JsonTokenType.String:
                {
                    CommonStaticHelper.GlobalLogger.LogError(
                        $"DoubleToDecimalConverter - Failed to convert {reader.GetString()} to decimal");
                    return null;
                }
                case JsonTokenType.Number:
                {
                    try
                    {
                        var value = reader.GetDouble();
                        var decimalVal = Convert.ToDecimal(value);
                            return decimalVal;
                    }
                    catch (Exception ex)
                    {
                        CommonStaticHelper.GlobalLogger.LogError(ex,
                            $"DoubleToDecimalConverter - Failed to convert {reader.GetDouble()} to decimal");
                        return null;
                    }
                }
            }
            throw new JsonException($"Invalid value for decimal conversion: {reader.TokenType}");
        }

        public override void Write(Utf8JsonWriter writer, decimal? value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value == null ? null : value.ToString()); 
        }
    }
}
