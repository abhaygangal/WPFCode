using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strxr.Trader.Common.Utils
{
    public static class ExpandoHelper
    {
        public static void AddProperty(dynamic expando, string propertyName, object value)
        {
            var expandoDict = expando as IDictionary<string, object?>;
            expandoDict.Add(propertyName, value);
        }

        public static void SetProperty(dynamic expando, string propertyName, object value)
        {
            var expandoDict = expando as IDictionary<string, object?>;
            if (expandoDict.ContainsKey(propertyName))
            {
                expandoDict[propertyName] = value;
            }
            else
            {
                expandoDict.Add(propertyName, value);
            }
        }

        public static IDictionary<string, object?> GetKvp(dynamic expando)
        {
            return expando as IDictionary<string, object?>;
        }

        public static List<string> GetProperties(dynamic expando)
        {
            var expandoDict = expando as IDictionary<string, object?>;
            return [.. expandoDict.Keys];
        }

        public static object? GetPropertyValue(dynamic expando, string propertyName)
        {
            var expandoDict = expando as IDictionary<string, object?>;
            return expandoDict.TryGetValue(propertyName, out var value) ? value : null;
        }
    }
}
