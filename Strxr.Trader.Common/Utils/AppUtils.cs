using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Reflection;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using log4net;
using log4net.Appender;
using log4net.Repository.Hierarchy;
using Strxr.Trader.Common.Authentication;
using Strxr.Trader.Common.Json;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Strxr.Trader.Common.Utils
{
    public static class AppUtils
    {
        public static readonly string AppDateFormat = "dd MMM yyyy hh:mm:ss tt";

        public static readonly JsonSerializerOptions WriteIndentedOption = new()
        {
            WriteIndented = true,
        };

        public static string? GetCurrentLogFileName()
        {
            var logRepository = LogManager.GetRepository() as Hierarchy;
            if (logRepository != null)
            {
                foreach (var appender in logRepository.Root.Appenders)
                {
                    if (appender is FileAppender fileAppender)
                    {
                        return fileAppender.File;
                    }
                }
            }
            return null;
        }

        public static object? ConvertToType(string? value, Type targetType)
        {
            if (targetType.IsGenericType && targetType.GetGenericTypeDefinition() == typeof(Nullable<>))
            {
                if (string.IsNullOrEmpty(value))
                {
                    return null;
                }

                var underlyingType = Nullable.GetUnderlyingType(targetType);
                return Convert.ChangeType(value, underlyingType);
            }

            return Convert.ChangeType(value, targetType);
        }

        public static string ToJsonString(this object? instance)
        {
            return instance == null ? string.Empty : JsonSerializer.Serialize(instance);
        }
        public static string ToJsonString(this object? instance, JsonSerializerOptions options)
        {
            return instance == null ? string.Empty : JsonSerializer.Serialize(instance, options);
        }

        public static DateTime UnixTimeStampToDateTime(double unixTimeStamp)
        {
            // Unix timestamp is seconds past epoch
            DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
            dateTime = dateTime.AddSeconds(unixTimeStamp).ToLocalTime();
            return dateTime;
        }

        public static DateTime ToDateTimeFromTicker(this string str)
        {
            return !string.IsNullOrEmpty(str) && double.TryParse(str, out var doubleVal)
                ? UnixTimeStampToDateTime(doubleVal)
                : new DateTime();
        }

        public static string ToAppFormatString(this DateTime datetime)
        {
            return datetime.ToString(AppDateFormat, CultureInfo.InvariantCulture);
        }

        public static DateTime ParseAppFormatDateTimeString(this string str)
        {
            return string.IsNullOrEmpty(str)
                ? new DateTime()
                : DateTime.ParseExact(str, AppDateFormat, CultureInfo.InvariantCulture);
        }

        public static string GetProductVersion()
        {
            var assemblyFilePath = Assembly.GetEntryAssembly()?.Location;
            if (assemblyFilePath != null)
            {
                var fileVersionInfo = FileVersionInfo.GetVersionInfo(assemblyFilePath);
                return fileVersionInfo.FileVersion ?? "version";
            }
            return "version";
        }

        public static TokenClaims ToTokenClaims(this JwtSecurityToken? jwtToken)
        {
            return jwtToken == null
                ? new TokenClaims
                {
                    Subject = string.Empty,
                    IsEmailVerified = string.Empty,
                    Iss = string.Empty,
                    CognitoUser = string.Empty,
                    OriginalJwtId = string.Empty,
                    Aud = string.Empty,
                    EventId = string.Empty,
                    TokenUse = string.Empty,
                    Name = string.Empty,
                    JwtId = string.Empty,
                    Email = string.Empty
                }
                : new TokenClaims
                {
                    Subject = jwtToken.Subject,
                    IsEmailVerified = jwtToken.Claims.FirstOrDefault<Claim>(c => c.Type == AppClaimTypes.IsEmailVerified)
                                          ?.Value ??
                                      string.Empty,
                    Iss = jwtToken.Claims.FirstOrDefault<Claim>(c => c.Type == AppClaimTypes.Iss)?.Value ?? string.Empty,
                    CognitoUser = jwtToken.Claims.FirstOrDefault<Claim>(c => c.Type == AppClaimTypes.CognitoUser)?.Value ??
                                  string.Empty,
                    OriginalJwtId = jwtToken.Claims.FirstOrDefault<Claim>(c => c.Type == AppClaimTypes.OriginalJwtId)?.Value ??
                                    string.Empty,
                    Aud = jwtToken.Claims.FirstOrDefault<Claim>(c => c.Type == AppClaimTypes.Aud)?.Value ?? string.Empty,
                    EventId = jwtToken.Claims.FirstOrDefault<Claim>(c => c.Type == AppClaimTypes.EventId)?.Value ??
                              string.Empty,
                    TokenUse = jwtToken.Claims.FirstOrDefault<Claim>(c => c.Type == AppClaimTypes.TokenUse)?.Value ??
                               string.Empty,
                    AuthTime = jwtToken.Claims.FirstOrDefault<Claim>(c => c.Type == AppClaimTypes.AuthTime)?.Value
                        .ToDateTimeFromTicker() ?? new DateTime(),
                    Name = jwtToken.Claims.FirstOrDefault<Claim>(c => c.Type == AppClaimTypes.Name)?.Value ?? string.Empty,
                    Expiry = jwtToken.Claims.FirstOrDefault<Claim>(c => c.Type == AppClaimTypes.Expiry)?.Value
                        .ToDateTimeFromTicker() ?? new DateTime(),
                    IssuedAat = jwtToken.Claims.FirstOrDefault<Claim>(c => c.Type == AppClaimTypes.IssuedAat)?.Value
                        .ToDateTimeFromTicker() ?? new DateTime(),
                    JwtId = jwtToken.Claims.FirstOrDefault<Claim>(c => c.Type == AppClaimTypes.JwtId)?.Value ?? string.Empty,
                    Email = jwtToken.Claims.FirstOrDefault<Claim>(c => c.Type == AppClaimTypes.Email)?.Value ?? string.Empty
                };
        }

        public static TokenClaims ToTokenClaims(this string token)
        {
            var handler = new JwtSecurityTokenHandler();
            JwtSecurityToken? jwtToken = handler.ReadJwtToken(token);
            return jwtToken.ToTokenClaims();
        }

        public static string? ToKmFormatString(this long? num)
        {
            if (num == null) return null;
            return Convert.ToDecimal(num.Value).ToKmFormatString();
        }

        public static string? ToKmFormatString(this decimal? num)
        {
            if (num == null) return null;
            return num.Value.ToKmFormatString();
        }

        public static string? ToKmFormatString(this decimal number, int decimalPlaces = 2)
        {
            var numberFormatString = decimalPlaces == 0 ? "0" : "0." + new string('#', decimalPlaces);
            switch (number)
            {
                case >= 1000000:
                    return (number / 1000000).ToString(numberFormatString) + "M";
                case >= 1000:
                    return (number / 1000).ToString(numberFormatString) + "K";
                default:
                    return number.ToString("0.###");
            }
        }


        public static string? ToStringWithSign(this decimal? num, int decimalPlaces)
        {
            if (num == null) return null;
            return num.Value.ToStringWithSign(decimalPlaces);
        }

        public static string? ToStringWithSign(this decimal number, int decimalPlaces)
        {
            var numberFormatString = decimalPlaces == 0 ? "0" : "0." + new string('#', decimalPlaces);
            return number switch
            {
                > 0 => "+" + Math.Abs(number).ToString(numberFormatString),
                < 0 => "-" + Math.Abs(number).ToString(numberFormatString),
                _ => number.ToString(numberFormatString)
            }; 
        }

    }
}
