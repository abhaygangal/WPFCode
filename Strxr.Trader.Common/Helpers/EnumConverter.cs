using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strxr.Trader.Common.Helpers
{
    public static class EnumConverter
    {
        // Convert enum to list of strings
        public static List<string> EnumToList<T>() where T : Enum
        {
            return [.. Enum.GetNames(typeof(T))];
        }

        // Convert string to enum
        public static T StringToEnum<T>(string value) where T : Enum
        {
            if (Enum.TryParse(typeof(T), value, out var result))
            {
                return (T)result;
            }
            throw new ArgumentException($"Invalid value '{value}' for enum '{typeof(T).Name}'");
        }
    }
}
